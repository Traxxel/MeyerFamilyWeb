using XXXYYYZZZ.Shared.Projects;

namespace XXXYYYZZZ.Infrastructure.Projects;

public interface IProjectService
{
    Task<IReadOnlyCollection<ProjectResponse>> GetProjectsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<ProjectOptionResponse>> GetAssignableUsersAsync(CancellationToken cancellationToken = default);

    Task<ProjectResponse> CreateAsync(ProjectUpsertRequest request, CancellationToken cancellationToken = default);

    Task<ProjectResponse?> UpdateAsync(Guid projectId, ProjectUpsertRequest request, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid projectId, CancellationToken cancellationToken = default);
}
