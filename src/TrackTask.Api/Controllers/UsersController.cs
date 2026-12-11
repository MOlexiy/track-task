using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrackTask.Application.Common.Models;
using TrackTask.Application.DTOs.Users;

namespace TrackTask.Api.Controllers;

/// <summary>
/// User directory and authenticated profile endpoints (contract stub).
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/users")]
[Produces("application/json")]
public sealed class UsersController : ControllerBase
{
    /// <summary>
    /// Returns the profile of the currently authenticated user derived from the JWT <c>sub</c> claim.
    /// </summary>
    /// <response code="200">Returns the current user's summary profile.</response>
    /// <response code="401">Missing or invalid JWT Bearer token.</response>
    /// <response code="501">Contract stub — business logic not implemented.</response>
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status501NotImplemented)]
    public Task<ActionResult<UserSummaryDto>> GetCurrentUser(CancellationToken cancellationToken)
        => throw new NotImplementedException("IUserService.GetCurrentUserAsync is not implemented in this contract-only build.");

    /// <summary>
    /// Lists and searches users (used by the frontend for task assignment and adding project members).
    /// </summary>
    /// <param name="query">Optional search text, active filter, and pagination parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Returns a paginated list of users.</response>
    /// <response code="400">Invalid pagination or filter parameters.</response>
    /// <response code="401">Missing or invalid JWT Bearer token.</response>
    /// <response code="501">Contract stub — business logic not implemented.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<UserSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status501NotImplemented)]
    public Task<ActionResult<PagedResult<UserSummaryDto>>> GetUsers(
        [FromQuery] UserFilterQuery query,
        CancellationToken cancellationToken)
        => throw new NotImplementedException("IUserService.GetUsersAsync is not implemented in this contract-only build.");

    /// <summary>
    /// Retrieves a single user profile by ID.
    /// </summary>
    /// <param name="userId">Unique identifier of the user.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Returns the requested user profile.</response>
    /// <response code="401">Missing or invalid JWT Bearer token.</response>
    /// <response code="404">User with the specified ID was not found.</response>
    /// <response code="501">Contract stub — business logic not implemented.</response>
    [HttpGet("{userId:guid}")]
    [ProducesResponseType(typeof(UserSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status501NotImplemented)]
    public Task<ActionResult<UserSummaryDto>> GetUserById(
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
        => throw new NotImplementedException("IUserService.GetByIdAsync is not implemented in this contract-only build.");
}
