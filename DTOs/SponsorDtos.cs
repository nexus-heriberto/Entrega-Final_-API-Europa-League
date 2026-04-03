using EuropaLeagueAPI.Entities.Enums;

namespace EuropaLeagueAPI.DTOs;

public class SponsorCreateDto
{
    public string Name { get; set; } = string.Empty;
    public SponsorCategory Category { get; set; }
    public string? WebsiteUrl { get; set; }
}

public class SponsorResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public SponsorCategory Category { get; set; }
    public string? WebsiteUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class LinkTeamToSponsorDto
{
    public int TeamId { get; set; }
}
