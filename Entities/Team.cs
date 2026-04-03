namespace EuropaLeagueAPI.Entities;

public class Team
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;

    public ICollection<TeamSponsor> TeamSponsors { get; set; } = new List<TeamSponsor>();
}
