using EuropaLeagueAPI.DTOs;

namespace EuropaLeagueAPI.Interfaces;

public interface ITournamentService
{
    Task<IReadOnlyList<TournamentResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TournamentResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TeamResponseDto>?> GetTeamsAsync(int tournamentId, CancellationToken cancellationToken = default);
    Task<(TournamentResponseDto? Tournament, bool DuplicateNameSeason)> CreateAsync(
        TournamentCreateDto dto,
        CancellationToken cancellationToken = default);
    Task<(bool Success, bool NotFound, bool DuplicateNameSeason)> UpdateAsync(
        int id,
        TournamentCreateDto dto,
        CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
