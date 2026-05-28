using EuropaLeagueAPI.DTOs;

namespace EuropaLeagueAPI.Interfaces;

public interface ITeamService
{
    Task<IReadOnlyList<TeamResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TeamResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SponsorResponseDto>?> GetSponsorsAsync(int teamId, CancellationToken cancellationToken = default);
    Task<TeamResponseDto> CreateAsync(TeamCreateDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, TeamCreateDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
