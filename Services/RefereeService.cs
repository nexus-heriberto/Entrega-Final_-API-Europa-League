using AutoMapper;
using EuropaLeagueAPI.DTOs;
using EuropaLeagueAPI.Interfaces;

namespace EuropaLeagueAPI.Services;

public class RefereeService : IRefereeService
{
    private readonly IRefereeRepository _repository;
    private readonly IMapper _mapper;

    public RefereeService(IRefereeRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<RefereeResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var referees = await _repository.GetAllAsync(cancellationToken);
        return _mapper.Map<List<RefereeResponseDto>>(referees);
    }

    public async Task<RefereeResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var referee = await _repository.GetByIdAsync(id, cancellationToken);
        return referee is null ? null : _mapper.Map<RefereeResponseDto>(referee);
    }

    public async Task<RefereeResponseDto> CreateAsync(RefereeCreateDto dto, CancellationToken cancellationToken = default)
    {
        var referee = _mapper.Map<Entities.Referee>(dto);
        referee.CreatedAt = DateTime.UtcNow;

        await _repository.AddAsync(referee, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return _mapper.Map<RefereeResponseDto>(referee);
    }

    public async Task<bool> UpdateAsync(int id, RefereeCreateDto dto, CancellationToken cancellationToken = default)
    {
        var referee = await _repository.GetByIdAsync(id, cancellationToken);
        if (referee is null)
            return false;

        _mapper.Map(dto, referee);
        referee.UpdatedAt = DateTime.UtcNow;

        _repository.Update(referee);
        await _repository.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var referee = await _repository.GetByIdAsync(id, cancellationToken);
        if (referee is null)
            return false;

        _repository.Remove(referee);
        await _repository.SaveChangesAsync(cancellationToken);

        return true;
    }
}
