using EuropaLeagueAPI.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace YourNamespace.Data
{
    public interface ITeamRepository
    {
        Task<List<Team>> GetAllAsync();
        Task<Team> GetByIdAsync(int id);
        Task AddAsync(Team team);
        Task UpdateAsync(Team team);
        Task DeleteAsync(int id);
        Task<int> SaveChangesAsync();
    }
}