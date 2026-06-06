using XXXYYYZZZ.Domain.Entities;
using XXXYYYZZZ.Domain.Enums;
using XXXYYYZZZ.Infrastructure.Persistence;
using XXXYYYZZZ.Shared.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace XXXYYYZZZ.Infrastructure.Auth;

public sealed class UserManagementService(
    XXXYYYZZZDbContext dbContext,
    IPasswordHasher passwordHasher,
    IPasswordPolicyValidator passwordPolicyValidator,
    ILogger<UserManagementService> logger) : IUserManagementService
{
    public async Task<IReadOnlyCollection<UserListItemResponse>> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await dbContext.Users
            .AsNoTracking()
            .Include(user => user.UserRoles)
            .ThenInclude(userRole => userRole.Role)
            .OrderBy(user => user.DisplayName ?? user.UserName)
            .ToListAsync(cancellationToken);

        return users.Select(MapUser).ToArray();
    }

    public async Task<IReadOnlyCollection<RoleOptionResponse>> GetRolesAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Roles
            .AsNoTracking()
            .OrderBy(role => role.Name)
            .Select(role => new RoleOptionResponse
            {
                Name = role.Name,
                Description = role.Description
            })
            .ToArrayAsync(cancellationToken);
    }

    public async Task<UserManagementResult<UserListItemResponse>> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedUserName = request.UserName.Trim();
        var normalizedEmail = request.Email.Trim();
        var normalizedDisplayName = request.DisplayName.Trim();

        var validationErrors = await ValidateUserRequestAsync(normalizedUserName, normalizedEmail, request.Roles, cancellationToken);
        validationErrors.AddRange(passwordPolicyValidator.Validate(request.Password).Errors);
        if (validationErrors.Count > 0)
        {
            return UserManagementResult<UserListItemResponse>.Failure(validationErrors);
        }

        var roles = await LoadRolesAsync(request.Roles, cancellationToken);
        var user = new User
        {
            UserName = normalizedUserName,
            Email = normalizedEmail,
            DisplayName = normalizedDisplayName,
            PasswordHash = passwordHasher.HashPassword(request.Password),
            IsActive = request.IsActive,
            Status = request.IsActive ? UserStatus.Active : UserStatus.Inactive
        };

        foreach (var role in roles)
        {
            user.UserRoles.Add(new UserRole
            {
                RoleId = role.Id,
                Role = role
            });
        }

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Created user {UserName} with {RoleCount} roles.", user.UserName, roles.Count);

        return UserManagementResult<UserListItemResponse>.Success(await GetUserByIdAsync(user.Id, cancellationToken));
    }

    public async Task<UserManagementResult<UserListItemResponse>> UpdateUserAsync(Guid userId, UpdateUserRequest request, CancellationToken cancellationToken = default)
    {
        var user = await dbContext.Users
            .Include(candidate => candidate.UserRoles)
            .ThenInclude(userRole => userRole.Role)
            .SingleOrDefaultAsync(candidate => candidate.Id == userId, cancellationToken);

        if (user is null)
        {
            return UserManagementResult<UserListItemResponse>.Failure("Der Benutzer wurde nicht gefunden.");
        }

        var normalizedUserName = request.UserName.Trim();
        var normalizedEmail = request.Email.Trim();
        var normalizedDisplayName = request.DisplayName.Trim();

        var validationErrors = await ValidateUserRequestAsync(normalizedUserName, normalizedEmail, request.Roles, cancellationToken, userId);
        if (!Enum.TryParse<UserStatus>(request.Status, true, out var status))
        {
            validationErrors.Add("Der angegebene Status ist ungueltig.");
        }

        if (validationErrors.Count > 0)
        {
            return UserManagementResult<UserListItemResponse>.Failure(validationErrors);
        }

        var roles = await LoadRolesAsync(request.Roles, cancellationToken);

        user.UserName = normalizedUserName;
        user.Email = normalizedEmail;
        user.DisplayName = normalizedDisplayName;
        user.IsActive = request.IsActive;
        user.Status = status;

        dbContext.UserRoles.RemoveRange(user.UserRoles);
        user.UserRoles.Clear();

        foreach (var role in roles)
        {
            user.UserRoles.Add(new UserRole
            {
                UserId = user.Id,
                RoleId = role.Id
            });
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Updated user {UserId}.", user.Id);

        return UserManagementResult<UserListItemResponse>.Success(await GetUserByIdAsync(user.Id, cancellationToken));
    }

    public async Task<UserManagementResult<bool>> ResetPasswordAsync(Guid userId, ResetUserPasswordRequest request, CancellationToken cancellationToken = default)
    {
        var user = await dbContext.Users.SingleOrDefaultAsync(candidate => candidate.Id == userId, cancellationToken);
        if (user is null)
        {
            return UserManagementResult<bool>.Failure("Der Benutzer wurde nicht gefunden.");
        }

        var passwordValidation = passwordPolicyValidator.Validate(request.NewPassword);
        if (!passwordValidation.IsValid)
        {
            return UserManagementResult<bool>.Failure(passwordValidation.Errors);
        }

        user.PasswordHash = passwordHasher.HashPassword(request.NewPassword);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Reset password for user {UserId}.", user.Id);

        return UserManagementResult<bool>.Success(true);
    }

    private async Task<List<string>> ValidateUserRequestAsync(
        string userName,
        string email,
        IReadOnlyCollection<string> requestedRoles,
        CancellationToken cancellationToken,
        Guid? currentUserId = null)
    {
        var errors = new List<string>();

        if (requestedRoles.Count == 0)
        {
            errors.Add("Mindestens eine Rolle muss ausgewaehlt werden.");
        }

        var userNameExists = await dbContext.Users
            .AnyAsync(user => user.UserName == userName && user.Id != currentUserId, cancellationToken);
        if (userNameExists)
        {
            errors.Add("Der Benutzername ist bereits vergeben.");
        }

        var emailExists = await dbContext.Users
            .AnyAsync(user => user.Email == email && user.Id != currentUserId, cancellationToken);
        if (emailExists)
        {
            errors.Add("Die E-Mail-Adresse ist bereits vergeben.");
        }

        var validRoleNames = await dbContext.Roles
            .Select(role => role.Name)
            .ToListAsync(cancellationToken);
        var unknownRoles = requestedRoles
            .Where(role => !validRoleNames.Contains(role, StringComparer.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (unknownRoles.Length > 0)
        {
            errors.Add($"Unbekannte Rollen: {string.Join(", ", unknownRoles)}.");
        }

        return errors;
    }

    private async Task<List<Role>> LoadRolesAsync(IReadOnlyCollection<string> roleNames, CancellationToken cancellationToken)
    {
        return await dbContext.Roles
            .Where(role => roleNames.Contains(role.Name))
            .ToListAsync(cancellationToken);
    }

    private Task<UserListItemResponse> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return dbContext.Users
            .AsNoTracking()
            .Include(user => user.UserRoles)
            .ThenInclude(userRole => userRole.Role)
            .Where(user => user.Id == userId)
            .SingleAsync(cancellationToken)
            .ContinueWith(task => MapUser(task.Result), cancellationToken);
    }

    private static UserListItemResponse MapUser(User user) =>
        new()
        {
            UserId = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            DisplayName = user.DisplayName ?? user.UserName,
            IsActive = user.IsActive,
            Status = user.Status.ToString(),
            Roles = user.UserRoles
                .Select(userRole => userRole.Role!.Name)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(roleName => roleName)
                .ToArray()
        };
}
