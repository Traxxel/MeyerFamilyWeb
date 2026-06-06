using XXXYYYZZZ.Infrastructure.Auth;
using XXXYYYZZZ.Shared.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace XXXYYYZZZ.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public sealed class UsersController(IUserManagementService userManagementService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<UserListItemResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<UserListItemResponse>>> GetUsers(CancellationToken cancellationToken)
    {
        return Ok(await userManagementService.GetUsersAsync(cancellationToken));
    }

    [HttpGet("roles")]
    [ProducesResponseType<IReadOnlyCollection<RoleOptionResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<RoleOptionResponse>>> GetRoles(CancellationToken cancellationToken)
    {
        return Ok(await userManagementService.GetRolesAsync(cancellationToken));
    }

    [HttpPost]
    [ProducesResponseType<UserListItemResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserListItemResponse>> Create([FromBody] CreateUserRequest request, CancellationToken cancellationToken)
    {
        var result = await userManagementService.CreateUserAsync(request, cancellationToken);
        if (!result.Succeeded || result.Value is null)
        {
            return ValidationProblem(CreateValidationProblem(result.Errors));
        }

        return CreatedAtAction(nameof(GetUsers), new { id = result.Value.UserId }, result.Value);
    }

    [HttpPut("{userId:guid}")]
    [ProducesResponseType<UserListItemResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserListItemResponse>> Update(Guid userId, [FromBody] UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var result = await userManagementService.UpdateUserAsync(userId, request, cancellationToken);
        if (!result.Succeeded || result.Value is null)
        {
            return ValidationProblem(CreateValidationProblem(result.Errors));
        }

        return Ok(result.Value);
    }

    [HttpPost("{userId:guid}/reset-password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResetPassword(Guid userId, [FromBody] ResetUserPasswordRequest request, CancellationToken cancellationToken)
    {
        var result = await userManagementService.ResetPasswordAsync(userId, request, cancellationToken);
        if (!result.Succeeded)
        {
            return ValidationProblem(CreateValidationProblem(result.Errors));
        }

        return NoContent();
    }

    private static ValidationProblemDetails CreateValidationProblem(IReadOnlyCollection<string> errors)
    {
        return new ValidationProblemDetails(new Dictionary<string, string[]>
        {
            ["request"] = errors.ToArray()
        })
        {
            Title = "Validierung fehlgeschlagen",
            Status = StatusCodes.Status400BadRequest
        };
    }
}
