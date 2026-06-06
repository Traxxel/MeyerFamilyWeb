namespace XXXYYYZZZ.Shared.Projects;

public sealed class ProjectResponse
{
    public Guid ProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? DueDateUtc { get; set; }
    public Guid? OwnerUserId { get; set; }
    public string OwnerDisplayName { get; set; } = string.Empty;
    public bool IsArchived { get; set; }
}
