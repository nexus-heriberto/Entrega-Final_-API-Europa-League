using System.Collections.Generic;
using System.Threading.Tasks;

namespace YourNamespace.Services
{
    public interface ITeamService
    {
        Task<IEnumerable<TeamDto>> GetAllTeamsAsync();
        Task<TeamDto> GetTeamByIdAsync(int id);
        Task AddTeamAsync(TeamDto teamDto);
        Task UpdateTeamAsync(TeamDto teamDto);
        Task DeleteTeamAsync(int id);
    }
}
namespace EuropaLeagueAPI.Interfaces
{
    public class ITeamService
    {
    }
}
