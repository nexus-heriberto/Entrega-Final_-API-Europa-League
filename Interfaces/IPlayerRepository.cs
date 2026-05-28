using EuropaLeagueAPI.Entities;

namespace EuropaLeagueAPI.Interfaces;

public interface IPlayerRepository
{
    Task<IReadOnlyList<Player>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Player?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Player?> GetByIdWithTeamAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> TeamExistsAsync(int teamId, CancellationToken cancellationToken = default);
    Task<bool> ShirtNumberExistsAsync(
        int teamId,
        int shirtNumber,
        int? excludePlayerId = null,
        CancellationToken cancellationToken = default);
    Task AddAsync(Player player, CancellationToken cancellationToken = default);
    void Update(Player player);
    void Remove(Player player);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
