using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrackTask.Infrastructure.Persistence;

namespace TrackTask.Api.Controllers;

/// <summary>
/// Service and database health check endpoint.
/// </summary>
[ApiController]
[Route("api/v1/health")]
[Produces("application/json")]
public sealed class HealthController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public HealthController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Verifies API liveness and PostgreSQL database connectivity.
    /// </summary>
    /// <response code="200">API and PostgreSQL database are healthy.</response>
    /// <response code="503">PostgreSQL database is unreachable.</response>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(HealthStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(HealthStatusResponse), StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<HealthStatusResponse>> GetHealth(CancellationToken cancellationToken)
    {
        var canConnect = await _dbContext.Database.CanConnectAsync(cancellationToken);
        var response = new HealthStatusResponse
        {
            Status = canConnect ? "Healthy" : "Unhealthy",
            Database = canConnect ? "Connected" : "Disconnected",
            TimestampUtc = DateTimeOffset.UtcNow
        };

        return canConnect
            ? Ok(response)
            : StatusCode(StatusCodes.Status503ServiceUnavailable, response);
    }
}

/// <summary>
/// Health status payload returned by <c>GET /api/v1/health</c>.
/// </summary>
public sealed record HealthStatusResponse
{
    /// <example>Healthy</example>
    public string Status { get; init; } = string.Empty;

    /// <example>Connected</example>
    public string Database { get; init; } = string.Empty;

    public DateTimeOffset TimestampUtc { get; init; }
}
