using EuropaLeagueAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace EuropaLeagueAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Sponsor> Sponsors => Set<Sponsor>();
    public DbSet<TeamSponsor> TeamSponsors => Set<TeamSponsor>();
    public DbSet<Referee> Referees => Set<Referee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Team>(entity =>
        {
            entity.ToTable("Teams");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Id).HasColumnName("id");
            entity.Property(t => t.Name).IsRequired();
            entity.Property(t => t.Country).IsRequired();
        });

        // Sponsor.Name: MaxLength 100 alineado con [StringLength(100)] en la entidad
        modelBuilder.Entity<Sponsor>(entity =>
        {
            entity.ToTable("Sponsors");
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(100);
            entity.HasIndex(s => s.Name).IsUnique();
            entity.Property(s => s.Category).HasConversion<int>();
            entity.Property(s => s.WebsiteUrl).HasMaxLength(500);
            entity.Property(s => s.CreatedAt).IsRequired();
            entity.Property(s => s.UpdatedAt).IsRequired(false);
        });

        // N:M Team <-> Sponsor mediante tabla intermedia TeamSponsor (un par Team+Sponsor no se repite)
        modelBuilder.Entity<TeamSponsor>(entity =>
        {
            entity.ToTable("TeamSponsors");
            entity.HasKey(tt => tt.Id);
            entity.Property(tt => tt.AssociatedFrom).IsRequired();
            entity.HasIndex(tt => new { tt.TeamId, tt.SponsorId }).IsUnique();

            entity.HasOne(tt => tt.Team)
                .WithMany(t => t.TeamSponsors)
                .HasForeignKey(tt => tt.TeamId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(tt => tt.Sponsor)
                .WithMany(s => s.TeamSponsors)
                .HasForeignKey(tt => tt.SponsorId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Referee>(entity =>
        {
            entity.ToTable("Referees");
            entity.HasKey(r => r.Id);
            entity.Property(r => r.FirstName).IsRequired().HasMaxLength(80);
            entity.Property(r => r.LastName).IsRequired().HasMaxLength(80);
            entity.Property(r => r.Nationality).IsRequired().HasMaxLength(80);
            entity.Property(r => r.CreatedAt).IsRequired();
            entity.Property(r => r.UpdatedAt).IsRequired(false);
        });
    }
}
