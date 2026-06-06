using XXXYYYZZZ.Shared.Auth;

namespace XXXYYYZZZ.Infrastructure.Auth;

public interface IUserManagementService
{
    Task<IReadOnlyCollection<UserListItemResponse>> GetUsersAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<RoleOptionResponse>> GetRolesAsync(CancellationToken cancellationToken = default);

    Task<UserManagementResult<UserListItemResponse>> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default);

    Task<UserManagementResult<UserListItemResponse>> UpdateUserAsync(Guid userId, UpdateUserRequest request, CancellationToken cancellationToken = default);

    Task<UserManagementResult<bool>> ResetPasswordAsync(Guid userId, ResetUserPasswordRequest request, CancellationToken cancellationToken = default);
}
