using AutoMapper;
using EuropaLeagueAPI.DTOs;
using EuropaLeagueAPI.Interfaces;

namespace EuropaLeagueAPI.Services;

public class MatchService : IMatchService
{
    private readonly IMatchRepository _repository;
    private readonly IMapper _mapper;

    public MatchService(IMatchRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<MatchResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var matches = await _repository.GetAllAsync(cancellationToken);
        return _mapper.Map<List<MatchResponseDto>>(matches);
    }

    public async Task<MatchResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var match = await _repository.GetByIdAsync(id, cancellationToken);
        return match is null ? null : _mapper.Map<MatchResponseDto>(match);
    }

    public async Task<(MatchResponseDto? Match, MatchServiceError? Error)> CreateAsync(
        MatchCreateDto dto,
        CancellationToken cancellationToken = default)
    {
        var validationError = await ValidateAsync(dto, cancellationToken);
        if (validationError is not null)
            return (null, validationError);

        var match = _mapper.Map<Entities.Match>(dto);
        match.CreatedAt = DateTime.UtcNow;

        await _repository.AddAsync(match, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        var created = await _repository.GetByIdAsync(match.Id, cancellationToken);
        return (_mapper.Map<MatchResponseDto>(created!), null);
    }

    public async Task<(bool Success, MatchServiceError? Error)> UpdateAsync(
        int id,
        MatchCreateDto dto,
        CancellationToken cancellationToken = default)
    {
        var match = await _repository.GetByIdTrackedAsync(id, cancellationToken);
        if (match is null)
            return (false, MatchServiceError.NotFound);

        var validationError = await ValidateAsync(dto, cancellationToken, id);
        if (validationError is not null)
            return (false, validationError);

        _mapper.Map(dto, match);
        match.UpdatedAt = DateTime.UtcNow;

        _repository.Update(match);
        await _repository.SaveChangesAsync(cancellationToken);

        return (true, null);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var match = await _repository.GetByIdTrackedAsync(id, cancellationToken);
        if (match is null)
            return false;

        _repository.Remove(match);
        await _repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task<MatchServiceError?> ValidateAsync(
        MatchCreateDto dto,
        CancellationToken cancellationToken,
        int? excludeMatchId = null)
    {
        if (!await _repository.TournamentExistsAsync(dto.TournamentId, cancellationToken))
            return MatchServiceError.TournamentNotFound;

        if (!await _repository.TeamExistsAsync(dto.HomeTeamId, cancellationToken))
            return MatchServiceError.HomeTeamNotFound;

        if (!await _repository.TeamExistsAsync(dto.AwayTeamId, cancellationToken))
            return MatchServiceError.AwayTeamNotFound;

        if (dto.RefereeId.HasValue
            && !await _repository.RefereeExistsAsync(dto.RefereeId.Value, cancellationToken))
            return MatchServiceError.RefereeNotFound;

        if (dto.HomeTeamId == dto.AwayTeamId)
            return MatchServiceError.SameHomeAndAwayTeam;

        if (!await _repository.BothTeamsInTournamentAsync(
                dto.TournamentId,
                dto.HomeTeamId,
                dto.AwayTeamId,
                cancellationToken))
            return MatchServiceError.TeamsNotInTournament;

        if (await _repository.DuplicateMatchExistsAsync(
                dto.TournamentId,
                dto.Matchday,
                dto.HomeTeamId,
                dto.AwayTeamId,
                excludeMatchId,
                cancellationToken))
            return MatchServiceError.DuplicateMatch;

        return null;
    }
}
