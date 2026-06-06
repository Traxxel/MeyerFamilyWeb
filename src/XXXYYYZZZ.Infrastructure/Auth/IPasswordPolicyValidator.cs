namespace XXXYYYZZZ.Infrastructure.Auth;

public interface IPasswordPolicyValidator
{
    PasswordPolicyValidationResult Validate(string password);
}
