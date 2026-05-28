using EuropaLeagueAPI.DTOs;

namespace EuropaLeagueAPI.Interfaces;

public interface IPlayerService
{
    Task<IReadOnlyList<PlayerResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PlayerResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<(PlayerResponseDto? Player, bool TeamNotFound, bool DuplicateShirt)> CreateAsync(
        PlayerCreateDto dto,
        CancellationToken cancellationToken = default);
    Task<(bool Success, bool NotFound, bool TeamNotFound, bool DuplicateShirt)> UpdateAsync(
        int id,
        PlayerCreateDto dto,
        CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
