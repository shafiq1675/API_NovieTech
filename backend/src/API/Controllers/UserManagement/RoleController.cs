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
    public class RoleController : ControllerBase
    {
        private readonly IUserService _userService;

        public RoleController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Get all roles
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Administrator,Manager")]
        public async Task<ActionResult<ApiResponse<List<RoleDto>>>> GetRoles(CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _userService.GetRolesAsync(cancellationToken);
                return Ok(new ApiResponse<List<RoleDto>>
                {
                    Success = true,
                    Message = "Roles retrieved successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<List<RoleDto>>
                {
                    Success = false,
                    Message = $"An error occurred: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Create new role
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public async Task<ActionResult<ApiResponse<RoleDto>>> CreateRole([FromBody] NovieTech.API.Core.DTOs.Auth.CreateRoleRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _userService.CreateRoleAsync(request, cancellationToken);
                return Created($"api/user-management/role/{result.RoleId}", new ApiResponse<RoleDto>
                {
                    Success = true,
                    Message = "Role created successfully",
                    Data = result
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ApiResponse<RoleDto>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<RoleDto>
                {
                    Success = false,
                    Message = $"An error occurred: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Assign role to user
        /// </summary>
        [HttpPost("{roleId}/assign-to-user/{userId}")]
        [Authorize(Roles = "Administrator")]
        public async Task<ActionResult<ApiResponse<string>>> AssignRoleToUser(int roleId, int userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _userService.AssignRoleToUserAsync(userId, roleId, cancellationToken);
                return Ok(new ApiResponse<string>
                {
                    Success = result,
                    Message = result ? "Role assigned successfully" : "Failed to assign role"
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
        /// Remove role from user
        /// </summary>
        [HttpDelete("{roleId}/remove-from-user/{userId}")]
        [Authorize(Roles = "Administrator")]
        public async Task<ActionResult<ApiResponse<string>>> RemoveRoleFromUser(int roleId, int userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _userService.RemoveRoleFromUserAsync(userId, roleId, cancellationToken);
                return Ok(new ApiResponse<string>
                {
                    Success = result,
                    Message = result ? "Role removed successfully" : "Failed to remove role"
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

