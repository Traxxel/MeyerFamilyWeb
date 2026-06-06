using XXXYYYZZZ.Infrastructure.Projects;
using XXXYYYZZZ.Shared.Projects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace XXXYYYZZZ.Api.Controllers;

[ApiController]
[Route("api/projects")]
[Authorize]
public sealed class ProjectsController(IProjectService projectService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<ProjectResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<ProjectResponse>>> GetProjects(CancellationToken cancellationToken)
    {
        return Ok(await projectService.GetProjectsAsync(cancellationToken));
    }

    [HttpGet("options/users")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType<IReadOnlyCollection<ProjectOptionResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<ProjectOptionResponse>>> GetAssignableUsers(CancellationToken cancellationToken)
    {
        return Ok(await projectService.GetAssignableUsersAsync(cancellationToken));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType<ProjectResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ProjectResponse>> Create([FromBody] ProjectUpsertRequest request, CancellationToken cancellationToken)
    {
        var project = await projectService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetProjects), new { id = project.ProjectId }, project);
    }

    [HttpPut("{projectId:guid}")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType<ProjectResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProjectResponse>> Update(Guid projectId, [FromBody] ProjectUpsertRequest request, CancellationToken cancellationToken)
    {
        var project = await projectService.UpdateAsync(projectId, request, cancellationToken);
        return project is null ? NotFound() : Ok(project);
    }

    [HttpDelete("{projectId:guid}")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid projectId, CancellationToken cancellationToken)
    {
        var deleted = await projectService.DeleteAsync(projectId, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
