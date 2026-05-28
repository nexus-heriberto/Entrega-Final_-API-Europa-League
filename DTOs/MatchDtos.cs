using EuropaLeagueAPI.Entities.Enums;

namespace EuropaLeagueAPI.DTOs;

public class MatchCreateDto
{
    public int TournamentId { get; set; }
    public int HomeTeamId { get; set; }
    public int AwayTeamId { get; set; }
    public int? RefereeId { get; set; }
    public int Matchday { get; set; }
    public DateTime ScheduledAt { get; set; }
    public string? Venue { get; set; }
    public MatchStatus Status { get; set; } = MatchStatus.Scheduled;
}

public class MatchResponseDto
{
    public int Id { get; set; }
    public int TournamentId { get; set; }
    public string TournamentName { get; set; } = string.Empty;
    public int HomeTeamId { get; set; }
    public string HomeTeamName { get; set; } = string.Empty;
    public int AwayTeamId { get; set; }
    public string AwayTeamName { get; set; } = string.Empty;
    public int? RefereeId { get; set; }
    public string? RefereeName { get; set; }
    public int Matchday { get; set; }
    public DateTime ScheduledAt { get; set; }
    public string? Venue { get; set; }
    public MatchStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
