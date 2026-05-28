using EuropaLeagueAPI.Entities;

namespace EuropaLeagueAPI.Interfaces;

public interface ITournamentRepository
{
    Task<IReadOnlyList<Tournament>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Tournament?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> NameSeasonExistsAsync(
        string name,
        string season,
        int? excludeTournamentId = null,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Team>> GetTeamsByTournamentIdAsync(
        int tournamentId,
        CancellationToken cancellationToken = default);
    Task<int> GetRegisteredTeamsCountAsync(int tournamentId, CancellationToken cancellationToken = default);
    Task<Dictionary<int, int>> GetRegisteredTeamsCountsAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Tournament tournament, CancellationToken cancellationToken = default);
    void Update(Tournament tournament);
    void Remove(Tournament tournament);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
