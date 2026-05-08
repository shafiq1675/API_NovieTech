using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovieTech.API.Core.DTOs.Auth;
using NovieTech.API.Core.DTOs.Common;
using NovieTech.API.Core.Interfaces;

namespace NovieTech.API.Controllers.UserManagement
{
    [ApiController]
    [Route("api/user-management/[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Get all users with pagination
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Administrator,Manager")]
        public async Task<ActionResult<ApiResponse<PaginatedResponse<UserDto>>>> GetUsers(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50,
            [FromQuery] int? roleId = null,
            [FromQuery] int? branchId = null,
            [FromQuery] string status = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _userService.GetUsersAsync(page, pageSize, roleId, branchId, status, cancellationToken);
                return Ok(new ApiResponse<PaginatedResponse<UserDto>>
                {
                    Success = true,
                    Message = "Users retrieved successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<PaginatedResponse<UserDto>>
                {
                    Success = false,
                    Message = $"An error occurred: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Get user by ID
        /// </summary>
        [HttpGet("{userId}")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<UserDto>>> GetUserById(int userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _userService.GetUserByIdAsync(userId, cancellationToken);
                return Ok(new ApiResponse<UserDto>
                {
                    Success = true,
                    Message = "User retrieved successfully",
                    Data = result
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ApiResponse<UserDto>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<UserDto>
                {
                    Success = false,
                    Message = $"An error occurred: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Create new user
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public async Task<ActionResult<ApiResponse<UserDto>>> CreateUser([FromBody] NovieTech.API.Core.DTOs.Auth.CreateUserRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _userService.CreateUserAsync(request, cancellationToken);
                return Created($"api/user-management/user/{result.UserId}", new ApiResponse<UserDto>
                {
                    Success = true,
                    Message = "User created successfully",
                    Data = result
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ApiResponse<UserDto>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<UserDto>
                {
                    Success = false,
                    Message = $"An error occurred: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Update user
        /// </summary>
        [HttpPut("{userId}")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<UserDto>>> UpdateUser(int userId, [FromBody] NovieTech.API.Core.DTOs.Auth.UpdateUserRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _userService.UpdateUserAsync(userId, request, cancellationToken);
                return Ok(new ApiResponse<UserDto>
                {
                    Success = true,
                    Message = "User updated successfully",
                    Data = result
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ApiResponse<UserDto>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<UserDto>
                {
                    Success = false,
                    Message = $"An error occurred: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Delete user
        /// </summary>
        [HttpDelete("{userId}")]
        [Authorize(Roles = "Administrator")]
        public async Task<ActionResult<ApiResponse<string>>> DeleteUser(int userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _userService.DeleteUserAsync(userId, cancellationToken);
                return Ok(new ApiResponse<string>
                {
                    Success = result,
                    Message = result ? "User deleted successfully" : "User not found",
                    Data = result ? "Deleted" : null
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
        /// Change password
        /// </summary>
        [HttpPost("{userId}/change-password")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<string>>> ChangePassword(int userId, [FromBody] ChangePasswordRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _userService.ChangePasswordAsync(userId, request, cancellationToken);
                return Ok(new ApiResponse<string>
                {
                    Success = result,
                    Message = result ? "Password changed successfully" : "Password change failed",
                    Data = result ? "Changed" : null
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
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
    }
}

