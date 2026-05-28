using EuropaLeagueAPI.DTOs;
using EuropaLeagueAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EuropaLeagueAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MatchController : ControllerBase
{
    private readonly IMatchService _matchService;

    public MatchController(IMatchService matchService)
    {
        _matchService = matchService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MatchResponseDto>>> GetAll(CancellationToken ct)
    {
        var list = await _matchService.GetAllAsync(ct);
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MatchResponseDto>> GetById(int id, CancellationToken ct)
    {
        var match = await _matchService.GetByIdAsync(id, ct);
        if (match is null)
            return NotFound(new { message = $"Partido con ID {id} no encontrado" });
        return Ok(match);
    }

    [HttpPost]
    public async Task<ActionResult<MatchResponseDto>> Create(MatchCreateDto dto, CancellationToken ct)
    {
        var (match, error) = await _matchService.CreateAsync(dto, ct);

        return error switch
        {
            MatchServiceError.TournamentNotFound =>
                NotFound(new { message = $"No se encontró el torneo con ID {dto.TournamentId}" }),
            MatchServiceError.HomeTeamNotFound =>
                NotFound(new { message = $"No se encontró el equipo local con ID {dto.HomeTeamId}" }),
            MatchServiceError.AwayTeamNotFound =>
                NotFound(new { message = $"No se encontró el equipo visitante con ID {dto.AwayTeamId}" }),
            MatchServiceError.RefereeNotFound =>
                NotFound(new { message = $"No se encontró el árbitro con ID {dto.RefereeId}" }),
            MatchServiceError.SameHomeAndAwayTeam =>
                BadRequest(new { message = "El equipo local y visitante no pueden ser el mismo" }),
            MatchServiceError.TeamsNotInTournament =>
                BadRequest(new { message = "Ambos equipos deben estar inscritos en el torneo" }),
            MatchServiceError.DuplicateMatch =>
                Conflict(new { message = "Ya existe un partido con la misma jornada y equipos en este torneo" }),
            _ => CreatedAtAction(nameof(GetById), new { id = match!.Id }, match)
        };
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, MatchCreateDto dto, CancellationToken ct)
    {
        var (success, error) = await _matchService.UpdateAsync(id, dto, ct);

        return error switch
        {
            MatchServiceError.NotFound =>
                NotFound(new { message = $"Partido con ID {id} no encontrado" }),
            MatchServiceError.TournamentNotFound =>
                NotFound(new { message = $"No se encontró el torneo con ID {dto.TournamentId}" }),
            MatchServiceError.HomeTeamNotFound =>
                NotFound(new { message = $"No se encontró el equipo local con ID {dto.HomeTeamId}" }),
            MatchServiceError.AwayTeamNotFound =>
                NotFound(new { message = $"No se encontró el equipo visitante con ID {dto.AwayTeamId}" }),
            MatchServiceError.RefereeNotFound =>
                NotFound(new { message = $"No se encontró el árbitro con ID {dto.RefereeId}" }),
            MatchServiceError.SameHomeAndAwayTeam =>
                BadRequest(new { message = "El equipo local y visitante no pueden ser el mismo" }),
            MatchServiceError.TeamsNotInTournament =>
                BadRequest(new { message = "Ambos equipos deben estar inscritos en el torneo" }),
            MatchServiceError.DuplicateMatch =>
                Conflict(new { message = "Ya existe un partido con la misma jornada y equipos en este torneo" }),
            _ => NoContent()
        };
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _matchService.DeleteAsync(id, ct);
        if (!deleted)
            return NotFound(new { message = $"Partido con ID {id} no encontrado" });
        return NoContent();
    }
}
