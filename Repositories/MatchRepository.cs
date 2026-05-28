using EuropaLeagueAPI.Data;
using EuropaLeagueAPI.Entities;
using EuropaLeagueAPI.Interfaces;
using Microsoft.EntityFrameworkCore;
using MatchEntity = EuropaLeagueAPI.Entities.Match;

namespace EuropaLeagueAPI.Repositories;

public class MatchRepository : IMatchRepository
{
    private readonly AppDbContext _context;

    public MatchRepository(AppDbContext context)
    {
        _context = context;
    }

    private IQueryable<MatchEntity> WithDetails =>
        _context.Matches
            .AsNoTracking()
            .Include(m => m.Tournament)
            .Include(m => m.HomeTeam)
            .Include(m => m.AwayTeam)
            .Include(m => m.Referee);

    public async Task<IReadOnlyList<MatchEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await WithDetails
            .OrderBy(m => m.ScheduledAt)
            .ThenBy(m => m.Matchday)
            .ToListAsync(cancellationToken);
    }

    public async Task<MatchEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await WithDetails.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public async Task<MatchEntity?> GetByIdTrackedAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Matches.FindAsync([id], cancellationToken);
    }

    public async Task<bool> TournamentExistsAsync(int tournamentId, CancellationToken cancellationToken = default)
    {
        return await _context.Tournaments.AnyAsync(t => t.Id == tournamentId, cancellationToken);
    }

    public async Task<bool> TeamExistsAsync(int teamId, CancellationToken cancellationToken = default)
    {
        return await _context.Teams.AnyAsync(t => t.Id == teamId, cancellationToken);
    }

    public async Task<bool> RefereeExistsAsync(int refereeId, CancellationToken cancellationToken = default)
    {
        return await _context.Referees.AnyAsync(r => r.Id == refereeId, cancellationToken);
    }

    public async Task<bool> BothTeamsInTournamentAsync(
        int tournamentId,
        int homeTeamId,
        int awayTeamId,
        CancellationToken cancellationToken = default)
    {
        var registeredTeamIds = await _context.TournamentTeams
            .Where(tt => tt.TournamentId == tournamentId)
            .Select(tt => tt.TeamId)
            .ToListAsync(cancellationToken);

        return registeredTeamIds.Contains(homeTeamId) && registeredTeamIds.Contains(awayTeamId);
    }

    public async Task<bool> DuplicateMatchExistsAsync(
        int tournamentId,
        int matchday,
        int homeTeamId,
        int awayTeamId,
        int? excludeMatchId = null,
        CancellationToken cancellationToken = default)
    {
        return await _context.Matches.AnyAsync(
            m => m.TournamentId == tournamentId
                 && m.Matchday == matchday
                 && m.HomeTeamId == homeTeamId
                 && m.AwayTeamId == awayTeamId
                 && (excludeMatchId == null || m.Id != excludeMatchId),
            cancellationToken);
    }

    public async Task AddAsync(MatchEntity match, CancellationToken cancellationToken = default)
    {
        await _context.Matches.AddAsync(match, cancellationToken);
    }

    public void Update(MatchEntity match)
    {
        _context.Matches.Update(match);
    }

    public void Remove(MatchEntity match)
    {
        _context.Matches.Remove(match);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
