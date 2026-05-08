using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using NovieTech.API.Core.DTOs.Auth;
using NovieTech.API.Core.Interfaces;
using NovieTech.API.Infrastructure.Data;
using NovieTech.API.Infrastructure.Models.Auth;

namespace NovieTech.API.Infrastructure.Services.Security
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IPermissionService _permissionService;

        public AuthService(AppDbContext context, IConfiguration configuration, IPermissionService permissionService)
        {
            _context = context;
            _configuration = configuration;
            _permissionService = permissionService;
        }

        public async Task<LoginResponse> LoginAsync(Core.DTOs.Auth.LoginRequest request, CancellationToken cancellationToken = default)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ThenInclude(r => r.RolePermissions).ThenInclude(rp => rp.Permission)
                .Include(u => u.Branch)
                .FirstOrDefaultAsync(u => u.Username == request.Username, cancellationToken);

            if (user == null || !VerifyPassword(request.Password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Invalid credentials");
            }

            if (user.Status != "Active")
            {
                throw new UnauthorizedAccessException("User account is not active");
            }

            var token = GenerateJwtToken(user);
            var refreshToken = GenerateRefreshToken();

            // Save refresh token
            user.RefreshTokens.Add(new RefreshToken
            {
                Token = refreshToken,
                ExpiryDate = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            });

            user.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);

            var roles = user.UserRoles.Select(ur => ur.Role.RoleName).ToList();
            var permissions = user.UserRoles
                .SelectMany(ur => ur.Role.RolePermissions.Select(rp => rp.Permission.PermissionCode))
                .Distinct()
                .ToList();

            return new LoginResponse
            {
                Token = token,
                RefreshToken = refreshToken,
                ExpiresIn = int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "60") * 60,
                User = new UserDto
                {
                    UserId = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    BranchId = user.BranchId,
                    Roles = roles,
                    Permissions = permissions
                }
            };
        }

        public async Task<RefreshTokenResponse> RefreshTokenAsync(Core.DTOs.Auth.RefreshTokenRequest request, CancellationToken cancellationToken = default)
        {
            var refreshToken = await _context.RefreshTokens
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken && !rt.IsRevoked, cancellationToken);

            if (refreshToken == null || refreshToken.ExpiryDate < DateTime.UtcNow)
            {
                throw new UnauthorizedAccessException("Invalid or expired refresh token");
            }

            var user = refreshToken.User;
            var token = GenerateJwtToken(user);

            return new RefreshTokenResponse
            {
                Token = token,
                ExpiresIn = int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "60") * 60
            };
        }

        public async Task<bool> LogoutAsync(int userId, CancellationToken cancellationToken = default)
        {
            var user = await _context.Users
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

            if (user == null)
                return false;

            // Revoke all refresh tokens
            foreach (var token in user.RefreshTokens.Where(t => !t.IsRevoked))
            {
                token.IsRevoked = true;
            }

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<UserDto> RegisterUserAsync(Core.DTOs.Auth.RegisterUserRequest request, CancellationToken cancellationToken = default)
        {
            if (await _context.Users.AnyAsync(u => u.Username == request.Username, cancellationToken))
                throw new InvalidOperationException("Username already exists");

            if (await _context.Users.AnyAsync(u => u.Email == request.Email, cancellationToken))
                throw new InvalidOperationException("Email already exists");

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                BranchId = request.BranchId,
                EmployeeId = request.EmployeeId,
                PasswordHash = HashPassword(request.Password),
                Status = "Active",
                CreatedAt = DateTime.UtcNow
            };

            await _context.Users.AddAsync(user, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return new UserDto
            {
                UserId = user.Id,
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                BranchId = user.BranchId,
                Status = user.Status
            };
        }

        private string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:SecretKey"] ?? string.Empty);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
            };

            var roles = user.UserRoles.Select(ur => ur.Role.RoleName).ToList();
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "60")),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        private bool VerifyPassword(string password, string hash)
        {
            var hashOfInput = HashPassword(password);
            return hashOfInput == hash;
        }
    }
}
