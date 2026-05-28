using AutoMapper;
using EuropaLeagueAPI.DTOs;
using EuropaLeagueAPI.Entities;

namespace EuropaLeagueAPI.Mapping;

public class RefereeMappingProfile : Profile
{
    public RefereeMappingProfile()
    {
        CreateMap<Referee, RefereeResponseDto>();
        CreateMap<RefereeCreateDto, Referee>();
    }
}
