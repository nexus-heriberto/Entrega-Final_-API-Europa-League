using EuropaLeagueAPI.Entities;

namespace EuropaLeagueAPI.Interfaces;

public interface IMatchRepository
{
    Task<IReadOnlyList<Match>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Match?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Match?> GetByIdTrackedAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> TournamentExistsAsync(int tournamentId, CancellationToken cancellationToken = default);
    Task<bool> TeamExistsAsync(int teamId, CancellationToken cancellationToken = default);
    Task<bool> RefereeExistsAsync(int refereeId, CancellationToken cancellationToken = default);
    Task<bool> BothTeamsInTournamentAsync(
        int tournamentId,
        int homeTeamId,
        int awayTeamId,
        CancellationToken cancellationToken = default);
    Task<bool> DuplicateMatchExistsAsync(
        int tournamentId,
        int matchday,
        int homeTeamId,
        int awayTeamId,
        int? excludeMatchId = null,
        CancellationToken cancellationToken = default);
    Task AddAsync(Match match, CancellationToken cancellationToken = default);
    void Update(Match match);
    void Remove(Match match);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
