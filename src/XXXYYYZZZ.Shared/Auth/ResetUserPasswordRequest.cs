using System.ComponentModel.DataAnnotations;

namespace XXXYYYZZZ.Shared.Auth;

public sealed class ResetUserPasswordRequest
{
    [Required]
    [StringLength(PasswordRules.MaxLength, MinimumLength = PasswordRules.MinLength, ErrorMessage = "Das Passwort muss mindestens {2} und hoechstens {1} Zeichen lang sein.")]
    public string NewPassword { get; set; } = string.Empty;
}
