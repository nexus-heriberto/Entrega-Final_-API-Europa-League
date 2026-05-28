using AutoMapper;
using EuropaLeagueAPI.DTOs;
using EuropaLeagueAPI.Interfaces;

namespace EuropaLeagueAPI.Services;

public class PlayerService : IPlayerService
{
    private readonly IPlayerRepository _repository;
    private readonly IMapper _mapper;

    public PlayerService(IPlayerRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<PlayerResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var players = await _repository.GetAllAsync(cancellationToken);
        return _mapper.Map<List<PlayerResponseDto>>(players);
    }

    public async Task<PlayerResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var player = await _repository.GetByIdWithTeamAsync(id, cancellationToken);
        return player is null ? null : _mapper.Map<PlayerResponseDto>(player);
    }

    public async Task<(PlayerResponseDto? Player, bool TeamNotFound, bool DuplicateShirt)> CreateAsync(
        PlayerCreateDto dto,
        CancellationToken cancellationToken = default)
    {
        if (!await _repository.TeamExistsAsync(dto.TeamId, cancellationToken))
            return (null, true, false);

        if (await _repository.ShirtNumberExistsAsync(dto.TeamId, dto.ShirtNumber, cancellationToken: cancellationToken))
            return (null, false, true);

        var player = _mapper.Map<Entities.Player>(dto);
        player.CreatedAt = DateTime.UtcNow;

        await _repository.AddAsync(player, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        var created = await _repository.GetByIdWithTeamAsync(player.Id, cancellationToken);
        return (_mapper.Map<PlayerResponseDto>(created!), false, false);
    }

    public async Task<(bool Success, bool NotFound, bool TeamNotFound, bool DuplicateShirt)> UpdateAsync(
        int id,
        PlayerCreateDto dto,
        CancellationToken cancellationToken = default)
    {
        var player = await _repository.GetByIdAsync(id, cancellationToken);
        if (player is null)
            return (false, true, false, false);

        if (!await _repository.TeamExistsAsync(dto.TeamId, cancellationToken))
            return (false, false, true, false);

        if (await _repository.ShirtNumberExistsAsync(
                dto.TeamId,
                dto.ShirtNumber,
                id,
                cancellationToken))
            return (false, false, false, true);

        _mapper.Map(dto, player);
        player.UpdatedAt = DateTime.UtcNow;

        _repository.Update(player);
        await _repository.SaveChangesAsync(cancellationToken);

        return (true, false, false, false);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var player = await _repository.GetByIdAsync(id, cancellationToken);
        if (player is null)
            return false;

        _repository.Remove(player);
        await _repository.SaveChangesAsync(cancellationToken);
        return true;
    }
}
