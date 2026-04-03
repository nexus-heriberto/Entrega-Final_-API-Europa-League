using System.ComponentModel.DataAnnotations;
using EuropaLeagueAPI.Entities.Enums;

namespace EuropaLeagueAPI.Entities;

public class Sponsor
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public SponsorCategory Category { get; set; }

    [Url(ErrorMessage = "Debe ser una URL válida")]
    public string? WebsiteUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public ICollection<TeamSponsor> TeamSponsors { get; set; } = new List<TeamSponsor>();
}
