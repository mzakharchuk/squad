using Microsoft.AspNetCore.Mvc;
using SquadApi.Models;
using SquadApi.Services;

namespace SquadApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SquadController : ControllerBase
{
    private readonly ISquadProvider _provider;
    private readonly ILogger<SquadController> _logger;

    public SquadController(ISquadProvider provider, ILogger<SquadController> logger)
    {
        _provider = provider;
        _logger = logger;
    }

    // GET /api/squad?team=Manchester%20United
    [HttpGet]
    public async Task<ActionResult<SquadResponse>> Get([FromQuery] string team, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(team))
            return BadRequest("Query parameter 'team' is required.");

        try
        {
            var squad = await _provider.GetSquadAsync(team, ct);
            return Ok(squad);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get squad for {Team}", team);
            return BadRequest(ex.Message);
        }
    }
}