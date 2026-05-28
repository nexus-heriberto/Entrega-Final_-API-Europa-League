using EuropaLeagueAPI.Data;
using EuropaLeagueAPI.Entities;
using EuropaLeagueAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EuropaLeagueAPI.Repositories;

public class RefereeRepository : IRefereeRepository
{
    private readonly AppDbContext _context;

    public RefereeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Referee>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Referees
            .AsNoTracking()
            .OrderBy(r => r.LastName)
            .ThenBy(r => r.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task<Referee?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Referees.FindAsync([id], cancellationToken);
    }

    public async Task AddAsync(Referee referee, CancellationToken cancellationToken = default)
    {
        await _context.Referees.AddAsync(referee, cancellationToken);
    }

    public void Update(Referee referee)
    {
        _context.Referees.Update(referee);
    }

    public void Remove(Referee referee)
    {
        _context.Referees.Remove(referee);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
