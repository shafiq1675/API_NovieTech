using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovieTech.API.Core.DTOs.Auth;
using NovieTech.API.Core.DTOs.Common;
using NovieTech.API.Core.Interfaces;
using NovieTech.API.Infrastructure.Services.Security;

namespace NovieTech.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;

        public AuthController(IAuthService authService, IUserService userService)
        {
            _authService = authService;
            _userService = userService;
        }

        /// <summary>
        /// Login with username and password
        /// </summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<Core.DTOs.Auth.LoginResponse>>> Login([FromBody] Core.DTOs.Auth.LoginRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _authService.LoginAsync(request, cancellationToken);
                return Ok(new ApiResponse<Core.DTOs.Auth.LoginResponse>
                {
                    Success = true,
                    Message = "Login successful",
                    Data = result
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<Core.DTOs.Auth.LoginResponse>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<Core.DTOs.Auth.LoginResponse>
                {
                    Success = false,
                    Message = $"An error occurred: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Refresh JWT token
        /// </summary>
        [HttpPost("refresh-token")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<Core.DTOs.Auth.RefreshTokenResponse>>> RefreshToken([FromBody] Core.DTOs.Auth.RefreshTokenRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _authService.RefreshTokenAsync(request, cancellationToken);
                return Ok(new ApiResponse<Core.DTOs.Auth.RefreshTokenResponse>
                {
                    Success = true,
                    Message = "Token refreshed successfully",
                    Data = result
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<Core.DTOs.Auth.RefreshTokenResponse>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        /// <summary>
        /// Logout user
        /// </summary>
        [HttpPost("logout")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<string>>> Logout(CancellationToken cancellationToken)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _authService.LogoutAsync(userId, cancellationToken);
                
                return Ok(new ApiResponse<string>
                {
                    Success = result,
                    Message = result ? "Logged out successfully" : "Logout failed"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = $"An error occurred: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Register a new user
        /// </summary>
        [HttpPost("register")]
        [Authorize(Roles = "Administrator")]
        public async Task<ActionResult<ApiResponse<Core.DTOs.Auth.UserDto>>> Register([FromBody] Core.DTOs.Auth.RegisterUserRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _authService.RegisterUserAsync(request, cancellationToken);
                return Created(string.Empty, new ApiResponse<Core.DTOs.Auth.UserDto>
                {
                    Success = true,
                    Message = "User registered successfully",
                    Data = result
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ApiResponse<Core.DTOs.Auth.UserDto>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<Core.DTOs.Auth.UserDto>
                {
                    Success = false,
                    Message = $"An error occurred: {ex.Message}"
                });
            }
        }
    }
}

