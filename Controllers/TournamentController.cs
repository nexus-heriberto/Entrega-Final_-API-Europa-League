using EuropaLeagueAPI.DTOs;
using EuropaLeagueAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EuropaLeagueAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TournamentController : ControllerBase
{
    private readonly ITournamentService _tournamentService;

    public TournamentController(ITournamentService tournamentService)
    {
        _tournamentService = tournamentService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TournamentResponseDto>>> GetAll(CancellationToken ct)
    {
        var list = await _tournamentService.GetAllAsync(ct);
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TournamentResponseDto>> GetById(int id, CancellationToken ct)
    {
        var tournament = await _tournamentService.GetByIdAsync(id, ct);
        if (tournament is null)
            return NotFound(new { message = $"Torneo con ID {id} no encontrado" });
        return Ok(tournament);
    }

    [HttpGet("{id:int}/teams")]
    public async Task<ActionResult<IEnumerable<TeamResponseDto>>> GetTeams(int id, CancellationToken ct)
    {
        var teams = await _tournamentService.GetTeamsAsync(id, ct);
        if (teams is null)
            return NotFound(new { message = $"Torneo con ID {id} no encontrado" });
        return Ok(teams);
    }

    [HttpPost]
    public async Task<ActionResult<TournamentResponseDto>> Create(TournamentCreateDto dto, CancellationToken ct)
    {
        var (tournament, duplicate) = await _tournamentService.CreateAsync(dto, ct);

        if (duplicate)
            return Conflict(new { message = $"Ya existe un torneo '{dto.Name}' para la temporada '{dto.Season}'" });

        return CreatedAtAction(nameof(GetById), new { id = tournament!.Id }, tournament);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TournamentCreateDto dto, CancellationToken ct)
    {
        var (success, notFound, duplicate) = await _tournamentService.UpdateAsync(id, dto, ct);

        if (notFound)
            return NotFound(new { message = $"Torneo con ID {id} no encontrado" });

        if (duplicate)
            return Conflict(new { message = $"Ya existe un torneo '{dto.Name}' para la temporada '{dto.Season}'" });

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _tournamentService.DeleteAsync(id, ct);
        if (!deleted)
            return NotFound(new { message = $"Torneo con ID {id} no encontrado" });
        return NoContent();
    }
}
