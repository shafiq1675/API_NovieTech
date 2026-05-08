using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using NovieTech.API.Core.DTOs.Auth;
using NovieTech.API.Core.DTOs.Common;
using NovieTech.API.Core.Interfaces;
using NovieTech.API.Infrastructure.Data;
using NovieTech.API.Infrastructure.Models.Auth;

namespace NovieTech.API.Infrastructure.Services.Security
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly IRepository<User> _userRepository;

        public UserService(AppDbContext context, IRepository<User> userRepository)
        {
            _context = context;
            _userRepository = userRepository;
        }

        public async Task<PaginatedResponse<UserDto>> GetUsersAsync(int page, int pageSize, int? roleId = null, int? branchId = null, string status = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Users
                .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
                .Include(u => u.Branch)
                .AsQueryable();

            if (roleId.HasValue)
            {
                query = query.Where(u => u.UserRoles.Any(ur => ur.RoleId == roleId.Value));
            }

            if (branchId.HasValue)
            {
                query = query.Where(u => u.BranchId == branchId.Value);
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(u => u.Status == status);
            }

            var totalRecords = await query.CountAsync(cancellationToken);
            var users = await query
                .OrderBy(u => u.Username)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var userDtos = users.Select(u => new UserDto
            {
                UserId = u.Id,
                Username = u.Username,
                Email = u.Email,
                FirstName = u.FirstName,
                LastName = u.LastName,
                BranchId = u.BranchId,
                Status = u.Status,
                Roles = u.UserRoles.Select(ur => ur.Role.RoleName).ToList(),
                Permissions = new List<string>()
            }).ToList();

            return new PaginatedResponse<UserDto>
            {
                Data = userDtos,
                Pagination = new PaginationInfo
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
                }
            };
        }

        public async Task<UserDto> GetUserByIdAsync(int userId, CancellationToken cancellationToken = default)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

            if (user == null)
                throw new KeyNotFoundException($"User with ID {userId} not found");

            return new UserDto
            {
                UserId = user.Id,
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                BranchId = user.BranchId,
                Status = user.Status,
                Roles = user.UserRoles.Select(ur => ur.Role.RoleName).ToList()
            };
        }

        public async Task<UserDto> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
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

            await _userRepository.AddAsync(user, cancellationToken);
            await _userRepository.SaveAsync(cancellationToken);

            // Assign roles
            if (request.RoleIds.Any())
            {
                foreach (var roleId in request.RoleIds)
                {
                    var userRole = new UserRole
                    {
                        UserId = user.Id,
                        RoleId = roleId
                    };
                    _context.UserRoles.Add(userRole);
                }
                await _context.SaveChangesAsync(cancellationToken);
            }

            var roles = await _context.Roles
                .Where(r => request.RoleIds.Contains(r.Id))
                .Select(r => r.RoleName)
                .ToListAsync(cancellationToken);

            return new UserDto
            {
                UserId = user.Id,
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                BranchId = user.BranchId,
                Status = user.Status,
                Roles = roles
            };
        }

        public async Task<UserDto> UpdateUserAsync(int userId, UpdateUserRequest request, CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {userId} not found");

            user.Email = request.Email ?? user.Email;
            user.FirstName = request.FirstName ?? user.FirstName;
            user.LastName = request.LastName ?? user.LastName;
            user.Status = request.Status ?? user.Status;
            user.UpdatedAt = DateTime.UtcNow;

            _userRepository.Update(user);
            await _userRepository.SaveAsync(cancellationToken);

            var userRole = await _context.Users
                .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

            return new UserDto
            {
                UserId = user.Id,
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                BranchId = user.BranchId,
                Status = user.Status,
                Roles = userRole.UserRoles.Select(ur => ur.Role.RoleName).ToList()
            };
        }

        public async Task<bool> DeleteUserAsync(int userId, CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            if (user == null)
                return false;

            _userRepository.Delete(user);
            await _userRepository.SaveAsync(cancellationToken);
            return true;
        }

        public async Task<bool> ChangePasswordAsync(int userId, Core.Interfaces.ChangePasswordRequest request, CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            if (user == null)
                return false;

            if (HashPassword(request.CurrentPassword) != user.PasswordHash)
                throw new UnauthorizedAccessException("Current password is incorrect");

            user.PasswordHash = HashPassword(request.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;

            _userRepository.Update(user);
            await _userRepository.SaveAsync(cancellationToken);
            return true;
        }

        public async Task<List<RoleDto>> GetRolesAsync(CancellationToken cancellationToken = default)
        {
            var roles = await _context.Roles
                .Include(r => r.RolePermissions).ThenInclude(rp => rp.Permission)
                .ToListAsync(cancellationToken);

            return roles.Select(r => new RoleDto
            {
                RoleId = r.Id,
                RoleName = r.RoleName,
                RoleCode = r.RoleCode,
                RoleType = r.RoleType,
                Description = r.Description,
                Status = r.Status,
                Permissions = r.RolePermissions.Select(rp => new PermissionDto
                {
                    PermissionId = rp.Permission.Id,
                    PermissionName = rp.Permission.PermissionName,
                    PermissionCode = rp.Permission.PermissionCode,
                    PermissionType = rp.Permission.PermissionType,
                    Description = rp.Permission.Description
                }).ToList()
            }).ToList();
        }

        public async Task<RoleDto> CreateRoleAsync(CreateRoleRequest request, CancellationToken cancellationToken = default)
        {
            if (await _context.Roles.AnyAsync(r => r.RoleCode == request.RoleCode, cancellationToken))
                throw new InvalidOperationException("Role code already exists");

            var role = new Role
            {
                RoleName = request.RoleName,
                RoleCode = request.RoleCode,
                RoleType = request.RoleType,
                Description = request.Description,
                Status = "Active",
                CreatedAt = DateTime.UtcNow
            };

            _context.Roles.Add(role);
            await _context.SaveChangesAsync(cancellationToken);

            // Assign permissions
            if (request.PermissionIds.Any())
            {
                foreach (var permissionId in request.PermissionIds)
                {
                    var rolePermission = new RolePermission
                    {
                        RoleId = role.Id,
                        PermissionId = permissionId
                    };
                    _context.RolePermissions.Add(rolePermission);
                }
                await _context.SaveChangesAsync(cancellationToken);
            }

            var permissionsList = await _context.Permissions
                .Where(p => request.PermissionIds.Contains(p.Id))
                .ToListAsync(cancellationToken);

            return new RoleDto
            {
                RoleId = role.Id,
                RoleName = role.RoleName,
                RoleCode = role.RoleCode,
                RoleType = role.RoleType,
                Description = role.Description,
                Status = role.Status,
                Permissions = permissionsList.Select(p => new PermissionDto
                {
                    PermissionId = p.Id,
                    PermissionName = p.PermissionName,
                    PermissionCode = p.PermissionCode,
                    PermissionType = p.PermissionType,
                    Description = p.Description
                }).ToList()
            };
        }

        public async Task<bool> AssignRoleToUserAsync(int userId, int roleId, CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            if (user == null)
                return false;

            var roleExists = await _context.Roles.AnyAsync(r => r.Id == roleId, cancellationToken);
            if (!roleExists)
                return false;

            var userRole = new UserRole { UserId = userId, RoleId = roleId };
            _context.UserRoles.Add(userRole);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> RemoveRoleFromUserAsync(int userId, int roleId, CancellationToken cancellationToken = default)
        {
            var userRole = await _context.UserRoles
                .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId, cancellationToken);

            if (userRole == null)
                return false;

            _context.UserRoles.Remove(userRole);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }
    }
}
