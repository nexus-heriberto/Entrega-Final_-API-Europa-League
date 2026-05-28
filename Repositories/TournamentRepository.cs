using EuropaLeagueAPI.Data;
using EuropaLeagueAPI.Entities;
using EuropaLeagueAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EuropaLeagueAPI.Repositories;

public class TournamentRepository : ITournamentRepository
{
    private readonly AppDbContext _context;

    public TournamentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Tournament>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Tournaments
            .AsNoTracking()
            .OrderBy(t => t.Name)
            .ThenBy(t => t.Season)
            .ToListAsync(cancellationToken);
    }

    public async Task<Tournament?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Tournaments.FindAsync([id], cancellationToken);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Tournaments.AnyAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<bool> NameSeasonExistsAsync(
        string name,
        string season,
        int? excludeTournamentId = null,
        CancellationToken cancellationToken = default)
    {
        return await _context.Tournaments.AnyAsync(
            t => t.Name == name
                 && t.Season == season
                 && (excludeTournamentId == null || t.Id != excludeTournamentId),
            cancellationToken);
    }

    public async Task<IReadOnlyList<Team>> GetTeamsByTournamentIdAsync(
        int tournamentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.TournamentTeams
            .AsNoTracking()
            .Where(tt => tt.TournamentId == tournamentId)
            .Include(tt => tt.Team)
            .Select(tt => tt.Team!)
            .OrderBy(t => t.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetRegisteredTeamsCountAsync(
        int tournamentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.TournamentTeams.CountAsync(
            tt => tt.TournamentId == tournamentId,
            cancellationToken);
    }

    public async Task<Dictionary<int, int>> GetRegisteredTeamsCountsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.TournamentTeams
            .GroupBy(tt => tt.TournamentId)
            .Select(g => new { TournamentId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.TournamentId, x => x.Count, cancellationToken);
    }

    public async Task AddAsync(Tournament tournament, CancellationToken cancellationToken = default)
    {
        await _context.Tournaments.AddAsync(tournament, cancellationToken);
    }

    public void Update(Tournament tournament)
    {
        _context.Tournaments.Update(tournament);
    }

    public void Remove(Tournament tournament)
    {
        _context.Tournaments.Remove(tournament);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
