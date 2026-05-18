namespace EuropaLeagueAPI.Entities;

public class MatchResult
{
    public int MatchId { get; set; }
    public int HomeScore { get; set; }
    public int AwayScore { get; set; }
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

    public Match Match { get; set; } = null!;
}
