using AutoMapper;
using EuropaLeagueAPI.DTOs;
using EuropaLeagueAPI.Entities;

namespace EuropaLeagueAPI.Mapping;

public class PlayerMappingProfile : Profile
{
    public PlayerMappingProfile()
    {
        CreateMap<Player, PlayerResponseDto>()
            .ForMember(d => d.TeamName, o => o.MapFrom(s => s.Team.Name));
        CreateMap<PlayerCreateDto, Player>();
    }
}
