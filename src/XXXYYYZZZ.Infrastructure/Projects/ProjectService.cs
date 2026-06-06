using XXXYYYZZZ.Domain.Entities;
using XXXYYYZZZ.Domain.Enums;
using XXXYYYZZZ.Infrastructure.Persistence;
using XXXYYYZZZ.Shared.Projects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace XXXYYYZZZ.Infrastructure.Projects;

public sealed class ProjectService(XXXYYYZZZDbContext dbContext, ILogger<ProjectService> logger) : IProjectService
{
    public async Task<IReadOnlyCollection<ProjectResponse>> GetProjectsAsync(CancellationToken cancellationToken = default)
    {
        var projects = await dbContext.Projects
            .AsNoTracking()
            .Include(project => project.OwnerUser)
            .OrderBy(project => project.IsArchived)
            .ThenBy(project => project.DueDateUtc)
            .ThenBy(project => project.Name)
            .ToListAsync(cancellationToken);

        return projects.Select(MapProject).ToArray();
    }

    public async Task<IReadOnlyCollection<ProjectOptionResponse>> GetAssignableUsersAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Users
            .AsNoTracking()
            .Where(user => user.IsActive)
            .OrderBy(user => user.DisplayName ?? user.UserName)
            .Select(user => new ProjectOptionResponse
            {
                UserId = user.Id,
                DisplayName = user.DisplayName ?? user.UserName
            })
            .ToArrayAsync(cancellationToken);
    }

    public async Task<ProjectResponse> CreateAsync(ProjectUpsertRequest request, CancellationToken cancellationToken = default)
    {
        var project = new Project();
        await ApplyAsync(project, request, cancellationToken);

        dbContext.Projects.Add(project);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Created project {ProjectName}.", project.Name);

        return await GetByIdAsync(project.Id, cancellationToken);
    }

    public async Task<ProjectResponse?> UpdateAsync(Guid projectId, ProjectUpsertRequest request, CancellationToken cancellationToken = default)
    {
        var project = await dbContext.Projects.SingleOrDefaultAsync(candidate => candidate.Id == projectId, cancellationToken);
        if (project is null)
        {
            return null;
        }

        await ApplyAsync(project, request, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Updated project {ProjectId}.", project.Id);

        return await GetByIdAsync(project.Id, cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        var project = await dbContext.Projects.SingleOrDefaultAsync(candidate => candidate.Id == projectId, cancellationToken);
        if (project is null)
        {
            return false;
        }

        dbContext.Projects.Remove(project);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Deleted project {ProjectId}.", project.Id);
        return true;
    }

    private async Task ApplyAsync(Project project, ProjectUpsertRequest request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<ProjectStatus>(request.Status, true, out var status))
        {
            throw new InvalidOperationException("Der Projektstatus ist ungueltig.");
        }

        if (request.OwnerUserId.HasValue)
        {
            var ownerExists = await dbContext.Users.AnyAsync(user => user.Id == request.OwnerUserId.Value, cancellationToken);
            if (!ownerExists)
            {
                throw new InvalidOperationException("Der ausgewaehlte Projektverantwortliche wurde nicht gefunden.");
            }
        }

        project.Name = request.Name.Trim();
        project.Description = request.Description.Trim();
        project.Status = status;
        project.DueDateUtc = request.DueDateUtc;
        project.OwnerUserId = request.OwnerUserId;
        project.IsArchived = request.IsArchived;
    }

    private Task<ProjectResponse> GetByIdAsync(Guid projectId, CancellationToken cancellationToken)
    {
        return dbContext.Projects
            .AsNoTracking()
            .Include(project => project.OwnerUser)
            .Where(project => project.Id == projectId)
            .SingleAsync(cancellationToken)
            .ContinueWith(task => MapProject(task.Result), cancellationToken);
    }

    private static ProjectResponse MapProject(Project project) =>
        new()
        {
            ProjectId = project.Id,
            Name = project.Name,
            Description = project.Description,
            Status = project.Status.ToString(),
            DueDateUtc = project.DueDateUtc,
            OwnerUserId = project.OwnerUserId,
            OwnerDisplayName = project.OwnerUser == null ? string.Empty : project.OwnerUser.DisplayName ?? project.OwnerUser.UserName,
            IsArchived = project.IsArchived
        };
}
