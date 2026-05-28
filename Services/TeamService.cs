using AutoMapper;
using EuropaLeagueAPI.DTOs;
using EuropaLeagueAPI.Interfaces;

namespace EuropaLeagueAPI.Services;

public class TeamService : ITeamService
{
    private readonly ITeamRepository _repository;
    private readonly IMapper _mapper;

    public TeamService(ITeamRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<TeamResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var teams = await _repository.GetAllAsync(cancellationToken);
        return _mapper.Map<List<TeamResponseDto>>(teams);
    }

    public async Task<TeamResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var team = await _repository.GetByIdAsync(id, cancellationToken);
        return team is null ? null : _mapper.Map<TeamResponseDto>(team);
    }

    public async Task<IReadOnlyList<SponsorResponseDto>?> GetSponsorsAsync(
        int teamId,
        CancellationToken cancellationToken = default)
    {
        if (!await _repository.ExistsAsync(teamId, cancellationToken))
            return null;

        var sponsors = await _repository.GetSponsorsByTeamIdAsync(teamId, cancellationToken);
        return _mapper.Map<List<SponsorResponseDto>>(sponsors);
    }

    public async Task<TeamResponseDto> CreateAsync(TeamCreateDto dto, CancellationToken cancellationToken = default)
    {
        var team = _mapper.Map<Entities.Team>(dto);
        await _repository.AddAsync(team, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
        return _mapper.Map<TeamResponseDto>(team);
    }

    public async Task<bool> UpdateAsync(int id, TeamCreateDto dto, CancellationToken cancellationToken = default)
    {
        var team = await _repository.GetByIdAsync(id, cancellationToken);
        if (team is null)
            return false;

        _mapper.Map(dto, team);
        _repository.Update(team);
        await _repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var team = await _repository.GetByIdAsync(id, cancellationToken);
        if (team is null)
            return false;

        _repository.Remove(team);
        await _repository.SaveChangesAsync(cancellationToken);
        return true;
    }
}
