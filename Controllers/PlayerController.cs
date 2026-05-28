using EuropaLeagueAPI.DTOs;
using EuropaLeagueAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EuropaLeagueAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlayerController : ControllerBase
{
    private readonly IPlayerService _playerService;

    public PlayerController(IPlayerService playerService)
    {
        _playerService = playerService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PlayerResponseDto>>> GetAll(CancellationToken ct)
    {
        var list = await _playerService.GetAllAsync(ct);
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PlayerResponseDto>> GetById(int id, CancellationToken ct)
    {
        var player = await _playerService.GetByIdAsync(id, ct);
        if (player is null)
            return NotFound(new { message = $"Jugador con ID {id} no encontrado" });
        return Ok(player);
    }

    [HttpPost]
    public async Task<ActionResult<PlayerResponseDto>> Create(PlayerCreateDto dto, CancellationToken ct)
    {
        var (player, teamNotFound, duplicateShirt) = await _playerService.CreateAsync(dto, ct);

        if (teamNotFound)
            return NotFound(new { message = $"No se encontró el equipo con ID {dto.TeamId}" });

        if (duplicateShirt)
            return Conflict(new { message = $"El dorsal {dto.ShirtNumber} ya está asignado en ese equipo" });

        return CreatedAtAction(nameof(GetById), new { id = player!.Id }, player);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, PlayerCreateDto dto, CancellationToken ct)
    {
        var (success, notFound, teamNotFound, duplicateShirt) =
            await _playerService.UpdateAsync(id, dto, ct);

        if (notFound)
            return NotFound(new { message = $"Jugador con ID {id} no encontrado" });

        if (teamNotFound)
            return NotFound(new { message = $"No se encontró el equipo con ID {dto.TeamId}" });

        if (duplicateShirt)
            return Conflict(new { message = $"El dorsal {dto.ShirtNumber} ya está asignado en ese equipo" });

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _playerService.DeleteAsync(id, ct);
        if (!deleted)
            return NotFound(new { message = $"Jugador con ID {id} no encontrado" });
        return NoContent();
    }
}
