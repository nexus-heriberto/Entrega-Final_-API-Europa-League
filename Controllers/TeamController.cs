using EuropaLeagueAPI.DTOs;
using EuropaLeagueAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EuropaLeagueAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeamController : ControllerBase
{
    private readonly ITeamService _teamService;

    public TeamController(ITeamService teamService)
    {
        _teamService = teamService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TeamResponseDto>>> GetAll(CancellationToken ct)
    {
        var list = await _teamService.GetAllAsync(ct);
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TeamResponseDto>> GetById(int id, CancellationToken ct)
    {
        var team = await _teamService.GetByIdAsync(id, ct);
        if (team is null)
            return NotFound(new { message = $"Equipo con ID {id} no encontrado" });
        return Ok(team);
    }

    [HttpGet("{id:int}/sponsors")]
    public async Task<ActionResult<IEnumerable<SponsorResponseDto>>> GetSponsors(int id, CancellationToken ct)
    {
        var sponsors = await _teamService.GetSponsorsAsync(id, ct);
        if (sponsors is null)
            return NotFound(new { message = $"Equipo con ID {id} no encontrado" });
        return Ok(sponsors);
    }

    [HttpPost]
    public async Task<ActionResult<TeamResponseDto>> Create(TeamCreateDto dto, CancellationToken ct)
    {
        var created = await _teamService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TeamCreateDto dto, CancellationToken ct)
    {
        var updated = await _teamService.UpdateAsync(id, dto, ct);
        if (!updated)
            return NotFound(new { message = $"Equipo con ID {id} no encontrado" });
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _teamService.DeleteAsync(id, ct);
        if (!deleted)
            return NotFound(new { message = $"Equipo con ID {id} no encontrado" });
        return NoContent();
    }
}
