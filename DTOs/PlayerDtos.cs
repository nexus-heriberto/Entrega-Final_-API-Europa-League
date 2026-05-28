using EuropaLeagueAPI.Entities.Enums;

namespace EuropaLeagueAPI.DTOs;

public class PlayerCreateDto
{
    public int TeamId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int ShirtNumber { get; set; }
    public PlayerPosition Position { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Nationality { get; set; }
    public bool IsActive { get; set; } = true;
}

public class PlayerResponseDto
{
    public int Id { get; set; }
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int ShirtNumber { get; set; }
    public PlayerPosition Position { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Nationality { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
