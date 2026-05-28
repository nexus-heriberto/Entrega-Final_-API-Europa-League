using AutoMapper;
using EuropaLeagueAPI.DTOs;
using EuropaLeagueAPI.Entities;

namespace EuropaLeagueAPI.Mapping;

public class TeamMappingProfile : Profile
{
    public TeamMappingProfile()
    {
        CreateMap<Team, TeamResponseDto>();
        CreateMap<TeamCreateDto, Team>();
        CreateMap<Sponsor, SponsorResponseDto>();
    }
}
