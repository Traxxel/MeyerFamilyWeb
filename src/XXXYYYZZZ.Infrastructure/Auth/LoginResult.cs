using XXXYYYZZZ.Shared.Auth;

namespace XXXYYYZZZ.Infrastructure.Auth;

public sealed class LoginResult
{
    private LoginResult(bool succeeded, string? errorCode, string? errorMessage, CurrentUserResponse? user)
    {
        Succeeded = succeeded;
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
        User = user;
    }

    public bool Succeeded { get; }

    public string? ErrorCode { get; }

    public string? ErrorMessage { get; }

    public CurrentUserResponse? User { get; }

    public static LoginResult Success(CurrentUserResponse user) =>
        new(true, null, null, user);

    public static LoginResult Failure(string errorCode, string errorMessage) =>
        new(false, errorCode, errorMessage, null);
}
