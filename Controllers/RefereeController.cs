using EuropaLeagueAPI.DTOs;
using EuropaLeagueAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EuropaLeagueAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RefereeController : ControllerBase
{
    private readonly IRefereeService _refereeService;

    public RefereeController(IRefereeService refereeService)
    {
        _refereeService = refereeService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RefereeResponseDto>>> GetAll(CancellationToken ct)
    {
        var list = await _refereeService.GetAllAsync(ct);
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RefereeResponseDto>> GetById(int id, CancellationToken ct)
    {
        var referee = await _refereeService.GetByIdAsync(id, ct);
        if (referee is null)
            return NotFound(new { message = $"Árbitro con ID {id} no encontrado" });
        return Ok(referee);
    }

    [HttpPost]
    public async Task<ActionResult<RefereeResponseDto>> Create(RefereeCreateDto dto, CancellationToken ct)
    {
        var created = await _refereeService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, RefereeCreateDto dto, CancellationToken ct)
    {
        var updated = await _refereeService.UpdateAsync(id, dto, ct);
        if (!updated)
            return NotFound(new { message = $"Árbitro con ID {id} no encontrado" });
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _refereeService.DeleteAsync(id, ct);
        if (!deleted)
            return NotFound(new { message = $"Árbitro con ID {id} no encontrado" });
        return NoContent();
    }
}
