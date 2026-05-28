using AutoMapper;
using EuropaLeagueAPI.DTOs;
using EuropaLeagueAPI.Interfaces;

namespace EuropaLeagueAPI.Services;

public class TournamentService : ITournamentService
{
    private readonly ITournamentRepository _repository;
    private readonly IMapper _mapper;

    public TournamentService(ITournamentRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<TournamentResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var tournaments = await _repository.GetAllAsync(cancellationToken);
        var teamCounts = await _repository.GetRegisteredTeamsCountsAsync(cancellationToken);
        return MapTournaments(tournaments, teamCounts);
    }

    public async Task<TournamentResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var tournament = await _repository.GetByIdAsync(id, cancellationToken);
        if (tournament is null)
            return null;

        var count = await _repository.GetRegisteredTeamsCountAsync(id, cancellationToken);
        return MapTournament(tournament, count);
    }

    public async Task<IReadOnlyList<TeamResponseDto>?> GetTeamsAsync(
        int tournamentId,
        CancellationToken cancellationToken = default)
    {
        if (!await _repository.ExistsAsync(tournamentId, cancellationToken))
            return null;

        var teams = await _repository.GetTeamsByTournamentIdAsync(tournamentId, cancellationToken);
        return _mapper.Map<List<TeamResponseDto>>(teams);
    }

    public async Task<(TournamentResponseDto? Tournament, bool DuplicateNameSeason)> CreateAsync(
        TournamentCreateDto dto,
        CancellationToken cancellationToken = default)
    {
        if (await _repository.NameSeasonExistsAsync(dto.Name, dto.Season, cancellationToken: cancellationToken))
            return (null, true);

        var tournament = _mapper.Map<Entities.Tournament>(dto);
        tournament.CreatedAt = DateTime.UtcNow;

        await _repository.AddAsync(tournament, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return (MapTournament(tournament, 0), false);
    }

    public async Task<(bool Success, bool NotFound, bool DuplicateNameSeason)> UpdateAsync(
        int id,
        TournamentCreateDto dto,
        CancellationToken cancellationToken = default)
    {
        var tournament = await _repository.GetByIdAsync(id, cancellationToken);
        if (tournament is null)
            return (false, true, false);

        if (await _repository.NameSeasonExistsAsync(dto.Name, dto.Season, id, cancellationToken))
            return (false, false, true);

        _mapper.Map(dto, tournament);
        tournament.UpdatedAt = DateTime.UtcNow;

        _repository.Update(tournament);
        await _repository.SaveChangesAsync(cancellationToken);

        return (true, false, false);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var tournament = await _repository.GetByIdAsync(id, cancellationToken);
        if (tournament is null)
            return false;

        _repository.Remove(tournament);
        await _repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    private List<TournamentResponseDto> MapTournaments(
        IReadOnlyList<Entities.Tournament> tournaments,
        Dictionary<int, int> teamCounts)
    {
        return tournaments
            .Select(t => MapTournament(t, teamCounts.GetValueOrDefault(t.Id)))
            .ToList();
    }

    private TournamentResponseDto MapTournament(Entities.Tournament tournament, int registeredTeamsCount)
    {
        var dto = _mapper.Map<TournamentResponseDto>(tournament);
        dto.RegisteredTeamsCount = registeredTeamsCount;
        return dto;
    }
}
