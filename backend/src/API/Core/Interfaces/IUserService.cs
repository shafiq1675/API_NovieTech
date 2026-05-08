using NovieTech.API.Core.DTOs.Auth;
using NovieTech.API.Core.DTOs.Common;

namespace NovieTech.API.Core.Interfaces
{
    public interface IUserService
    {
        Task<PaginatedResponse<UserDto>> GetUsersAsync(int page, int pageSize, int? roleId = null, int? branchId = null, string status = null, CancellationToken cancellationToken = default);
        Task<UserDto> GetUserByIdAsync(int userId, CancellationToken cancellationToken = default);
        Task<UserDto> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default);
        Task<UserDto> UpdateUserAsync(int userId, UpdateUserRequest request, CancellationToken cancellationToken = default);
        Task<bool> DeleteUserAsync(int userId, CancellationToken cancellationToken = default);
        Task<bool> ChangePasswordAsync(int userId, ChangePasswordRequest request, CancellationToken cancellationToken = default);
        Task<List<RoleDto>> GetRolesAsync(CancellationToken cancellationToken = default);
        Task<RoleDto> CreateRoleAsync(CreateRoleRequest request, CancellationToken cancellationToken = default);
        Task<bool> AssignRoleToUserAsync(int userId, int roleId, CancellationToken cancellationToken = default);
        Task<bool> RemoveRoleFromUserAsync(int userId, int roleId, CancellationToken cancellationToken = default);
    }

    public class ChangePasswordRequest
    {
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
    }
}
