using EuropaLeagueAPI.Entities;

namespace EuropaLeagueAPI.Interfaces;

public interface IRefereeRepository
{
    Task<IReadOnlyList<Referee>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Referee?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(Referee referee, CancellationToken cancellationToken = default);
    void Update(Referee referee);
    void Remove(Referee referee);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
