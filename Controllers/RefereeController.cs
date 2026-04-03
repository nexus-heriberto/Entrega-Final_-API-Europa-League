using EuropaLeagueAPI.Data;
using EuropaLeagueAPI.DTOs;
using EuropaLeagueAPI.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuropaLeagueAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RefereeController : ControllerBase
{
    private readonly AppDbContext _db;

    public RefereeController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RefereeResponseDto>>> GetAll(CancellationToken ct)
    {
        var list = await _db.Referees
            .AsNoTracking()
            .OrderBy(r => r.LastName)
            .Select(r => new RefereeResponseDto
            {
                Id = r.Id,
                FirstName = r.FirstName,
                LastName = r.LastName,
                Nationality = r.Nationality,
                CreatedAt = r.CreatedAt,
                UpdatedAt = r.UpdatedAt
            })
            .ToListAsync(ct);
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RefereeResponseDto>> GetById(int id, CancellationToken ct)
    {
        var r = await _db.Referees.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (r is null)
            return NotFound(new { message = $"Árbitro con ID {id} no encontrado" });
        return Ok(new RefereeResponseDto
        {
            Id = r.Id,
            FirstName = r.FirstName,
            LastName = r.LastName,
            Nationality = r.Nationality,
            CreatedAt = r.CreatedAt,
            UpdatedAt = r.UpdatedAt
        });
    }

    [HttpPost]
    public async Task<ActionResult<RefereeResponseDto>> Create(RefereeCreateDto dto, CancellationToken ct)
    {
        var referee = new Referee
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Nationality = dto.Nationality,
            CreatedAt = DateTime.UtcNow
        };
        _db.Referees.Add(referee);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = referee.Id }, new RefereeResponseDto
        {
            Id = referee.Id,
            FirstName = referee.FirstName,
            LastName = referee.LastName,
            Nationality = referee.Nationality,
            CreatedAt = referee.CreatedAt,
            UpdatedAt = referee.UpdatedAt
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, RefereeCreateDto dto, CancellationToken ct)
    {
        var referee = await _db.Referees.FirstOrDefaultAsync(r => r.Id == id, ct);
        if (referee is null)
            return NotFound(new { message = $"Árbitro con ID {id} no encontrado" });
        referee.FirstName = dto.FirstName;
        referee.LastName = dto.LastName;
        referee.Nationality = dto.Nationality;
        referee.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var referee = await _db.Referees.FirstOrDefaultAsync(r => r.Id == id, ct);
        if (referee is null)
            return NotFound(new { message = $"Árbitro con ID {id} no encontrado" });
        _db.Referees.Remove(referee);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
