using EuropaLeagueAPI.Entities;

namespace EuropaLeagueAPI.Interfaces;

public interface ITeamRepository
{
    Task<IReadOnlyList<Team>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Team?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Sponsor>> GetSponsorsByTeamIdAsync(int teamId, CancellationToken cancellationToken = default);
    Task AddAsync(Team team, CancellationToken cancellationToken = default);
    void Update(Team team);
    void Remove(Team team);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
