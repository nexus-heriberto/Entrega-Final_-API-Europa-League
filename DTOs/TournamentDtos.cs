using EuropaLeagueAPI.Entities.Enums;

namespace EuropaLeagueAPI.DTOs;

public class TournamentCreateDto
{
    public string Name { get; set; } = string.Empty;
    public string Season { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public TournamentStatus Status { get; set; } = TournamentStatus.Planned;
}

public class TournamentResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Season { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public TournamentStatus Status { get; set; }
    public int RegisteredTeamsCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
