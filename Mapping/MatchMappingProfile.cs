using AutoMapper;
using EuropaLeagueAPI.DTOs;
using EuropaLeagueAPI.Entities;

namespace EuropaLeagueAPI.Mapping;

public class MatchMappingProfile : Profile
{
    public MatchMappingProfile()
    {
        CreateMap<Match, MatchResponseDto>()
            .ForMember(d => d.TournamentName, o => o.MapFrom(s => s.Tournament.Name))
            .ForMember(d => d.HomeTeamName, o => o.MapFrom(s => s.HomeTeam.Name))
            .ForMember(d => d.AwayTeamName, o => o.MapFrom(s => s.AwayTeam.Name))
            .ForMember(
                d => d.RefereeName,
                o => o.MapFrom(s => s.Referee == null
                    ? null
                    : $"{s.Referee.FirstName} {s.Referee.LastName}"));
        CreateMap<MatchCreateDto, Match>();
    }
}
