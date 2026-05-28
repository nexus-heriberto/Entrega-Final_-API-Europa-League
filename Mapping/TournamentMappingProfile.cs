using AutoMapper;
using EuropaLeagueAPI.DTOs;
using EuropaLeagueAPI.Entities;

namespace EuropaLeagueAPI.Mapping;

public class TournamentMappingProfile : Profile
{
    public TournamentMappingProfile()
    {
        CreateMap<Tournament, TournamentResponseDto>();
        CreateMap<TournamentCreateDto, Tournament>();
        CreateMap<Team, TeamResponseDto>();
    }
}
