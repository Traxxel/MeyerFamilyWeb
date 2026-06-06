using XXXYYYZZZ.Shared.Auth;

namespace XXXYYYZZZ.Infrastructure.Auth;

public interface ILoginService
{
    Task<LoginResult> AuthenticateAsync(LoginRequest request, CancellationToken cancellationToken = default);
}
