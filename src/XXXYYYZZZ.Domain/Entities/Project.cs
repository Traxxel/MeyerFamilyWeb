using XXXYYYZZZ.Domain.Common;
using XXXYYYZZZ.Domain.Enums;

namespace XXXYYYZZZ.Domain.Entities;

public sealed class Project : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ProjectStatus Status { get; set; } = ProjectStatus.Planned;
    public DateTime? DueDateUtc { get; set; }
    public Guid? OwnerUserId { get; set; }
    public User? OwnerUser { get; set; }
    public bool IsArchived { get; set; }
}
