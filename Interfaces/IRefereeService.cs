using EuropaLeagueAPI.DTOs;

namespace EuropaLeagueAPI.Interfaces;

public interface IRefereeService
{
    Task<IReadOnlyList<RefereeResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<RefereeResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<RefereeResponseDto> CreateAsync(RefereeCreateDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, RefereeCreateDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
