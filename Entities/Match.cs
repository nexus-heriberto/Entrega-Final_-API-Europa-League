using EuropaLeagueAPI.Entities.Enums;

namespace EuropaLeagueAPI.Entities;

public class Match
{
    public int Id { get; set; }
    public int TournamentId { get; set; }
    public int HomeTeamId { get; set; }
    public int AwayTeamId { get; set; }
    public int? RefereeId { get; set; }
    public int Matchday { get; set; }
    public DateTime ScheduledAt { get; set; }
    public string? Venue { get; set; }
    public MatchStatus Status { get; set; } = MatchStatus.Scheduled;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public Tournament Tournament { get; set; } = null!;
    public Team HomeTeam { get; set; } = null!;
    public Team AwayTeam { get; set; } = null!;
    public Referee? Referee { get; set; }
    public MatchResult? MatchResult { get; set; }
    public ICollection<Goal> Goals { get; set; } = new List<Goal>();
    public ICollection<Card> Cards { get; set; } = new List<Card>();
}
