using XXXYYYZZZ.Shared.Auth;

namespace XXXYYYZZZ.Infrastructure.Auth;

public sealed class PasswordPolicyValidator : IPasswordPolicyValidator
{
    public PasswordPolicyValidationResult Validate(string password)
    {
        var result = new PasswordPolicyValidationResult();

        if (string.IsNullOrWhiteSpace(password))
        {
            result.Errors.Add("Ein Passwort ist erforderlich.");
            return result;
        }

        if (password.Length < PasswordRules.MinLength)
        {
            result.Errors.Add($"Das Passwort muss mindestens {PasswordRules.MinLength} Zeichen lang sein.");
        }

        if (!password.Any(char.IsUpper))
        {
            result.Errors.Add("Das Passwort muss mindestens einen Grossbuchstaben enthalten.");
        }

        if (!password.Any(char.IsLower))
        {
            result.Errors.Add("Das Passwort muss mindestens einen Kleinbuchstaben enthalten.");
        }

        if (!password.Any(char.IsDigit))
        {
            result.Errors.Add("Das Passwort muss mindestens eine Zahl enthalten.");
        }

        if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
        {
            result.Errors.Add("Das Passwort muss mindestens ein Sonderzeichen enthalten.");
        }

        return result;
    }
}
