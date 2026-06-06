using System.ComponentModel.DataAnnotations;

namespace XXXYYYZZZ.Shared.Auth;

public sealed class CreateUserRequest
{
    [Required]
    [StringLength(256, MinimumLength = 3)]
    public string UserName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [StringLength(256)]
    public string DisplayName { get; set; } = string.Empty;

    [Required]
    [StringLength(PasswordRules.MaxLength, MinimumLength = PasswordRules.MinLength, ErrorMessage = "Das Passwort muss mindestens {2} und hoechstens {1} Zeichen lang sein.")]
    public string Password { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public IReadOnlyCollection<string> Roles { get; set; } = Array.Empty<string>();
}
