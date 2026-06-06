namespace XXXYYYZZZ.Shared.Auth;

/// <summary>
/// Zentrale Passwort-Längen für DataAnnotations und serverseitige Policy (müssen übereinstimmen).
/// </summary>
public static class PasswordRules
{
    public const int MinLength = 8;
    public const int MaxLength = 128;
}
