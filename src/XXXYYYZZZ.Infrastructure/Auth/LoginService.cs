using XXXYYYZZZ.Domain.Entities;
using XXXYYYZZZ.Infrastructure.Persistence;
using XXXYYYZZZ.Shared.Auth;
using Microsoft.EntityFrameworkCore;

namespace XXXYYYZZZ.Infrastructure.Auth;

public sealed class LoginService(XXXYYYZZZDbContext dbContext, IPasswordHasher passwordHasher) : ILoginService
{
    public async Task<LoginResult> AuthenticateAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var userNameOrEmail = request.UserNameOrEmail.Trim();

        if (string.IsNullOrWhiteSpace(userNameOrEmail) || string.IsNullOrWhiteSpace(request.Password))
        {
            return LoginResult.Failure("validation_error", "Benutzername oder E-Mail und Passwort sind erforderlich.");
        }

        var user = await dbContext.Users
            .AsNoTracking()
            .Include(candidate => candidate.UserRoles)
            .ThenInclude(userRole => userRole.Role)
            .SingleOrDefaultAsync(
                candidate => candidate.UserName == userNameOrEmail || candidate.Email == userNameOrEmail,
                cancellationToken);

        if (user is null)
        {
            return LoginResult.Failure("invalid_credentials", "Die Anmeldedaten sind ungueltig.");
        }

        if (!user.IsActive)
        {
            return LoginResult.Failure("account_inactive", "Dieses Benutzerkonto ist deaktiviert.");
        }

        if (!passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            return LoginResult.Failure("invalid_credentials", "Die Anmeldedaten sind ungueltig.");
        }

        return LoginResult.Success(CreateCurrentUserResponse(user));
    }

    private static CurrentUserResponse CreateCurrentUserResponse(User user) =>
        new()
        {
            UserId = user.Id,
            UserName = user.UserName,
            DisplayName = user.DisplayName ?? user.UserName,
            Email = user.Email,
            IsAuthenticated = true,
            Roles = user.UserRoles
                .Select(userRole => userRole.Role?.Name)
                .Where(roleName => !string.IsNullOrWhiteSpace(roleName))
                .Select(roleName => roleName!)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(roleName => roleName)
                .ToArray()
        };
}
