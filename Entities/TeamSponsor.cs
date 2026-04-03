namespace EuropaLeagueAPI.Entities;

public class TeamSponsor
{
    public int Id { get; set; }
    public int TeamId { get; set; }
    public Team Team { get; set; } = null!;
    public int SponsorId { get; set; }
    public Sponsor Sponsor { get; set; } = null!;
    public DateTime AssociatedFrom { get; set; } = DateTime.UtcNow;
}
