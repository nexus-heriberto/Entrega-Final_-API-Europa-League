using EuropaLeagueAPI.Data;
using EuropaLeagueAPI.DTOs;
using EuropaLeagueAPI.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuropaLeagueAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SponsorController : ControllerBase
{
    private readonly AppDbContext _db;

    public SponsorController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SponsorResponseDto>>> GetAll(CancellationToken ct)
    {
        var list = await _db.Sponsors
            .AsNoTracking()
            .Select(s => new SponsorResponseDto
            {
                Id = s.Id,
                Name = s.Name,
                Category = s.Category,
                WebsiteUrl = s.WebsiteUrl,
                CreatedAt = s.CreatedAt,
                UpdatedAt = s.UpdatedAt
            })
            .ToListAsync(ct);
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SponsorResponseDto>> GetById(int id, CancellationToken ct)
    {
        var s = await _db.Sponsors.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (s is null)
            return NotFound(new { message = $"Patrocinador con ID {id} no encontrado" });
        return Ok(new SponsorResponseDto
        {
            Id = s.Id,
            Name = s.Name,
            Category = s.Category,
            WebsiteUrl = s.WebsiteUrl,
            CreatedAt = s.CreatedAt,
            UpdatedAt = s.UpdatedAt
        });
    }

    [HttpGet("{id:int}/teams")]
    public async Task<ActionResult<IEnumerable<TeamResponseDto>>> GetTeams(int id, CancellationToken ct)
    {
        var exists = await _db.Sponsors.AnyAsync(s => s.Id == id, ct);
        if (!exists)
            return NotFound(new { message = $"Patrocinador con ID {id} no encontrado" });

        var teams = await _db.TeamSponsors
            .AsNoTracking()
            .Where(ts => ts.SponsorId == id)
            .Include(ts => ts.Team)
            .Select(ts => new TeamResponseDto
            {
                Id = ts.Team!.Id,
                Name = ts.Team.Name,
                Country = ts.Team.Country
            })
            .ToListAsync(ct);

        return Ok(teams);
    }

    [HttpPost]
    public async Task<ActionResult<SponsorResponseDto>> Create(SponsorCreateDto dto, CancellationToken ct)
    {
        var normalizedName = dto.Name.Trim();
        var nameTaken = await _db.Sponsors.AnyAsync(
            s => s.Name.ToLower() == normalizedName.ToLower(),
            ct);
        if (nameTaken)
            return Conflict(new { message = $"Ya existe un patrocinador con el nombre '{normalizedName}'" });

        var sponsor = MapToEntity(dto, normalizedName);
        sponsor.CreatedAt = DateTime.UtcNow;

        _db.Sponsors.Add(sponsor);
        await _db.SaveChangesAsync(ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = sponsor.Id },
            MapToResponseDto(sponsor));
    }

    private static Sponsor MapToEntity(SponsorCreateDto dto, string normalizedName)
    {
        return new Sponsor
        {
            Name = normalizedName,
            Category = dto.Category,
            WebsiteUrl = dto.WebsiteUrl
        };
    }

    private static SponsorResponseDto MapToResponseDto(Sponsor s) =>
        new()
        {
            Id = s.Id,
            Name = s.Name,
            Category = s.Category,
            WebsiteUrl = s.WebsiteUrl,
            CreatedAt = s.CreatedAt,
            UpdatedAt = s.UpdatedAt
        };

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SponsorCreateDto dto, CancellationToken ct)
    {
        var sponsor = await _db.Sponsors.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (sponsor is null)
            return NotFound(new { message = $"Patrocinador con ID {id} no encontrado" });

        var normalizedName = dto.Name.Trim();
        var nameTaken = await _db.Sponsors
            .AnyAsync(s => s.Id != id && s.Name.ToLower() == normalizedName.ToLower(), ct);
        if (nameTaken)
            return Conflict(new { message = $"Ya existe un patrocinador con el nombre '{normalizedName}'" });

        sponsor.Name = normalizedName;
        sponsor.Category = dto.Category;
        sponsor.WebsiteUrl = dto.WebsiteUrl;
        sponsor.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var sponsor = await _db.Sponsors.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (sponsor is null)
            return NotFound(new { message = $"Patrocinador con ID {id} no encontrado" });
        _db.Sponsors.Remove(sponsor);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    /// <summary>Asocia un equipo a este patrocinador (relación N:M mediante TeamSponsor).</summary>
    [HttpPost("{id:int}/teams")]
    public async Task<IActionResult> LinkTeam(int id, LinkTeamToSponsorDto dto, CancellationToken ct)
    {
        var sponsorExists = await _db.Sponsors.AnyAsync(s => s.Id == id, ct);
        if (!sponsorExists)
            return NotFound(new { message = $"Patrocinador con ID {id} no encontrado" });

        var teamExists = await _db.Teams.AnyAsync(t => t.Id == dto.TeamId, ct);
        if (!teamExists)
            return NotFound(new { message = $"No se encontró el equipo con ID {dto.TeamId}" });

        var already = await _db.TeamSponsors
            .AnyAsync(ts => ts.SponsorId == id && ts.TeamId == dto.TeamId, ct);
        if (already)
            return Conflict(new { message = "Este equipo ya está vinculado a este patrocinador" });

        _db.TeamSponsors.Add(new TeamSponsor
        {
            SponsorId = id,
            TeamId = dto.TeamId,
            AssociatedFrom = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(ct);
        return Ok(new { message = "Equipo vinculado al patrocinador" });
    }

    [HttpDelete("{id:int}/teams/{teamId:int}")]
    public async Task<IActionResult> UnlinkTeam(int id, int teamId, CancellationToken ct)
    {
        var link = await _db.TeamSponsors
            .FirstOrDefaultAsync(ts => ts.SponsorId == id && ts.TeamId == teamId, ct);
        if (link is null)
            return NotFound(new { message = "No existe la relación entre este patrocinador y el equipo" });

        _db.TeamSponsors.Remove(link);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
