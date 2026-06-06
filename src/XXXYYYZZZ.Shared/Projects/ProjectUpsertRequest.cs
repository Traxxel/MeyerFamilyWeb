using System.ComponentModel.DataAnnotations;

namespace XXXYYYZZZ.Shared.Projects;

public sealed class ProjectUpsertRequest
{
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string Status { get; set; } = "Planned";

    public DateTime? DueDateUtc { get; set; }

    public Guid? OwnerUserId { get; set; }

    public bool IsArchived { get; set; }
}
