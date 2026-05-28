using EuropaLeagueAPI.Data;
using EuropaLeagueAPI.Entities;
using EuropaLeagueAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EuropaLeagueAPI.Repositories;

public class PlayerRepository : IPlayerRepository
{
    private readonly AppDbContext _context;

    public PlayerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Player>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Players
            .AsNoTracking()
            .Include(p => p.Team)
            .OrderBy(p => p.LastName)
            .ThenBy(p => p.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task<Player?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Players.FindAsync([id], cancellationToken);
    }

    public async Task<Player?> GetByIdWithTeamAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Players
            .AsNoTracking()
            .Include(p => p.Team)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<bool> TeamExistsAsync(int teamId, CancellationToken cancellationToken = default)
    {
        return await _context.Teams.AnyAsync(t => t.Id == teamId, cancellationToken);
    }

    public async Task<bool> ShirtNumberExistsAsync(
        int teamId,
        int shirtNumber,
        int? excludePlayerId = null,
        CancellationToken cancellationToken = default)
    {
        return await _context.Players.AnyAsync(
            p => p.TeamId == teamId
                 && p.ShirtNumber == shirtNumber
                 && (excludePlayerId == null || p.Id != excludePlayerId),
            cancellationToken);
    }

    public async Task AddAsync(Player player, CancellationToken cancellationToken = default)
    {
        await _context.Players.AddAsync(player, cancellationToken);
    }

    public void Update(Player player)
    {
        _context.Players.Update(player);
    }

    public void Remove(Player player)
    {
        _context.Players.Remove(player);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
