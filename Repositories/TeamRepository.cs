using EuropaLeagueAPI.Data;
using EuropaLeagueAPI.Entities;
using EuropaLeagueAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EuropaLeagueAPI.Repositories;

public class TeamRepository : ITeamRepository
{
    private readonly AppDbContext _context;

    public TeamRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Team>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Teams
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Team?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Teams.FindAsync([id], cancellationToken);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Teams.AnyAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Sponsor>> GetSponsorsByTeamIdAsync(
        int teamId,
        CancellationToken cancellationToken = default)
    {
        return await _context.TeamSponsors
            .AsNoTracking()
            .Where(ts => ts.TeamId == teamId)
            .Include(ts => ts.Sponsor)
            .Select(ts => ts.Sponsor!)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Team team, CancellationToken cancellationToken = default)
    {
        await _context.Teams.AddAsync(team, cancellationToken);
    }

    public void Update(Team team)
    {
        _context.Teams.Update(team);
    }

    public void Remove(Team team)
    {
        _context.Teams.Remove(team);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
