using EuropaLeagueAPI.Data;
using EuropaLeagueAPI.DTOs;
using EuropaLeagueAPI.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuropaLeagueAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeamController : ControllerBase
{
    private readonly AppDbContext _db;

    public TeamController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TeamResponseDto>>> GetAll(CancellationToken ct)
    {
        var list = await _db.Teams
            .Select(t => new TeamResponseDto { Id = t.Id, Name = t.Name, Country = t.Country })
            .ToListAsync(ct);
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TeamResponseDto>> GetById(int id, CancellationToken ct)
    {
        var team = await _db.Teams.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct);
        if (team is null)
            return NotFound(new { message = $"Equipo con ID {id} no encontrado" });
        return Ok(new TeamResponseDto { Id = team.Id, Name = team.Name, Country = team.Country });
    }

    [HttpGet("{id:int}/sponsors")]
    public async Task<ActionResult<IEnumerable<SponsorResponseDto>>> GetSponsors(int id, CancellationToken ct)
    {
        var exists = await _db.Teams.AnyAsync(t => t.Id == id, ct);
        if (!exists)
            return NotFound(new { message = $"Equipo con ID {id} no encontrado" });

        var sponsors = await _db.TeamSponsors
            .AsNoTracking()
            .Where(ts => ts.TeamId == id)
            .Include(ts => ts.Sponsor)
            .Select(ts => new SponsorResponseDto
            {
                Id = ts.Sponsor!.Id,
                Name = ts.Sponsor.Name,
                Category = ts.Sponsor.Category,
                WebsiteUrl = ts.Sponsor.WebsiteUrl,
                CreatedAt = ts.Sponsor.CreatedAt,
                UpdatedAt = ts.Sponsor.UpdatedAt
            })
            .ToListAsync(ct);

        return Ok(sponsors);
    }

    [HttpPost]
    public async Task<ActionResult<TeamResponseDto>> Create(TeamCreateDto dto, CancellationToken ct)
    {
        var team = new Team { Name = dto.Name, Country = dto.Country };
        _db.Teams.Add(team);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = team.Id },
            new TeamResponseDto { Id = team.Id, Name = team.Name, Country = team.Country });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TeamCreateDto dto, CancellationToken ct)
    {
        var team = await _db.Teams.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (team is null)
            return NotFound(new { message = $"Equipo con ID {id} no encontrado" });
        team.Name = dto.Name;
        team.Country = dto.Country;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var team = await _db.Teams.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (team is null)
            return NotFound(new { message = $"Equipo con ID {id} no encontrado" });
        _db.Teams.Remove(team);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
