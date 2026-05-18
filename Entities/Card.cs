using EuropaLeagueAPI.Entities.Enums;

namespace EuropaLeagueAPI.Entities;

public class Card
{
    public int Id { get; set; }
    public int MatchId { get; set; }
    public int PlayerId { get; set; }
    public CardType Type { get; set; }
    public int Minute { get; set; }
    public string? Reason { get; set; }

    public Match Match { get; set; } = null!;
    public Player Player { get; set; } = null!;
}
