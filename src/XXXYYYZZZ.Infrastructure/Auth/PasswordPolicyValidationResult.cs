namespace XXXYYYZZZ.Infrastructure.Auth;

public sealed class PasswordPolicyValidationResult
{
    public bool IsValid => Errors.Count == 0;

    public List<string> Errors { get; } = [];
}
