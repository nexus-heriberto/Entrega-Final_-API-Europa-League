using EuropaLeagueAPI.DTOs;

namespace EuropaLeagueAPI.Interfaces;

public interface IMatchService
{
    Task<IReadOnlyList<MatchResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<MatchResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<(MatchResponseDto? Match, MatchServiceError? Error)> CreateAsync(
        MatchCreateDto dto,
        CancellationToken cancellationToken = default);
    Task<(bool Success, MatchServiceError? Error)> UpdateAsync(
        int id,
        MatchCreateDto dto,
        CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public enum MatchServiceError
{
    TournamentNotFound,
    HomeTeamNotFound,
    AwayTeamNotFound,
    RefereeNotFound,
    SameHomeAndAwayTeam,
    TeamsNotInTournament,
    DuplicateMatch,
    NotFound
}
