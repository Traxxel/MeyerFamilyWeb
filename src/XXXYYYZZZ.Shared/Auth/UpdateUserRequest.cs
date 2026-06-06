using System.ComponentModel.DataAnnotations;

namespace XXXYYYZZZ.Shared.Auth;

public sealed class UpdateUserRequest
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

    public bool IsActive { get; set; }

    [Required]
    public string Status { get; set; } = "Active";

    public IReadOnlyCollection<string> Roles { get; set; } = Array.Empty<string>();
}
