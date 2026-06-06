using System.ComponentModel.DataAnnotations;

namespace XXXYYYZZZ.Shared.Auth;

public sealed class LoginRequest
{
    [Required]
    [StringLength(256, MinimumLength = 3)]
    public string UserNameOrEmail { get; set; } = string.Empty;

    [Required]
    [StringLength(PasswordRules.MaxLength, MinimumLength = PasswordRules.MinLength, ErrorMessage = "Das Passwort muss mindestens {2} und hoechstens {1} Zeichen lang sein.")]
    public string Password { get; set; } = string.Empty;
}
