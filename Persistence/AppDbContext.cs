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
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Tournament> Tournaments => Set<Tournament>();
    public DbSet<TournamentTeam> TournamentTeams => Set<TournamentTeam>();
    public DbSet<Match> Matches => Set<Match>();
    public DbSet<MatchResult> MatchResults => Set<MatchResult>();
    public DbSet<Goal> Goals => Set<Goal>();
    public DbSet<Card> Cards => Set<Card>();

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

        modelBuilder.Entity<Player>(entity =>
        {
            entity.ToTable("Players");
            entity.HasKey(p => p.Id);

            entity.Property(p => p.FirstName).IsRequired().HasMaxLength(80);
            entity.Property(p => p.LastName).IsRequired().HasMaxLength(80);
            entity.Property(p => p.ShirtNumber).IsRequired();
            entity.Property(p => p.Position).HasConversion<int>();
            entity.Property(p => p.Nationality).HasMaxLength(80);
            entity.Property(p => p.IsActive).IsRequired().HasDefaultValue(true);
            entity.Property(p => p.CreatedAt).IsRequired();
            entity.Property(p => p.UpdatedAt).IsRequired(false);

            entity.HasIndex(p => new { p.TeamId, p.ShirtNumber }).IsUnique();
            entity.HasIndex(p => p.TeamId);

            entity.HasOne(p => p.Team)
                .WithMany(t => t.Players)
                .HasForeignKey(p => p.TeamId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Tournament>(entity =>
        {
            entity.ToTable("Tournaments");
            entity.HasKey(t => t.Id);

            entity.Property(t => t.Name).IsRequired().HasMaxLength(120);
            entity.Property(t => t.Season).IsRequired().HasMaxLength(20);
            entity.Property(t => t.Country).IsRequired().HasMaxLength(80);
            entity.Property(t => t.StartDate).IsRequired();
            entity.Property(t => t.Status).HasConversion<int>();
            entity.Property(t => t.CreatedAt).IsRequired();
            entity.Property(t => t.UpdatedAt).IsRequired(false);

            entity.HasIndex(t => new { t.Name, t.Season }).IsUnique();
        });

        modelBuilder.Entity<TournamentTeam>(entity =>
        {
            entity.ToTable("TournamentTeams");
            entity.HasKey(tt => tt.Id);

            entity.Property(tt => tt.RegisteredAt).IsRequired();
            entity.Property(tt => tt.Points).IsRequired().HasDefaultValue(0);
            entity.Property(tt => tt.Played).IsRequired().HasDefaultValue(0);
            entity.Property(tt => tt.Won).IsRequired().HasDefaultValue(0);
            entity.Property(tt => tt.Drawn).IsRequired().HasDefaultValue(0);
            entity.Property(tt => tt.Lost).IsRequired().HasDefaultValue(0);
            entity.Property(tt => tt.GoalsFor).IsRequired().HasDefaultValue(0);
            entity.Property(tt => tt.GoalsAgainst).IsRequired().HasDefaultValue(0);

            entity.HasIndex(tt => new { tt.TournamentId, tt.TeamId }).IsUnique();
            entity.HasIndex(tt => tt.TournamentId);

            entity.HasOne(tt => tt.Tournament)
                .WithMany(t => t.TournamentTeams)
                .HasForeignKey(tt => tt.TournamentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(tt => tt.Team)
                .WithMany(t => t.TournamentTeams)
                .HasForeignKey(tt => tt.TeamId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Match>(entity =>
        {
            entity.ToTable("Matches", t => t.HasCheckConstraint(
                "CK_Matches_DifferentTeams",
                "[HomeTeamId] <> [AwayTeamId]"));
            entity.HasKey(m => m.Id);

            entity.Property(m => m.Matchday).IsRequired();
            entity.Property(m => m.ScheduledAt).IsRequired();
            entity.Property(m => m.Venue).HasMaxLength(120);
            entity.Property(m => m.Status).HasConversion<int>();
            entity.Property(m => m.CreatedAt).IsRequired();
            entity.Property(m => m.UpdatedAt).IsRequired(false);

            entity.HasIndex(m => new { m.TournamentId, m.Matchday });
            entity.HasIndex(m => new { m.TournamentId, m.ScheduledAt });
            entity.HasIndex(m => new { m.TournamentId, m.Matchday, m.HomeTeamId, m.AwayTeamId }).IsUnique();

            entity.HasOne(m => m.Tournament)
                .WithMany(t => t.Matches)
                .HasForeignKey(m => m.TournamentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(m => m.HomeTeam)
                .WithMany(t => t.HomeMatches)
                .HasForeignKey(m => m.HomeTeamId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.AwayTeam)
                .WithMany(t => t.AwayMatches)
                .HasForeignKey(m => m.AwayTeamId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.Referee)
                .WithMany(r => r.Matches)
                .HasForeignKey(m => m.RefereeId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<MatchResult>(entity =>
        {
            entity.ToTable("MatchResults", t => t.HasCheckConstraint(
                "CK_MatchResults_NonNegativeScores",
                "[HomeScore] >= 0 AND [AwayScore] >= 0"));
            entity.HasKey(mr => mr.MatchId);

            entity.Property(mr => mr.HomeScore).IsRequired();
            entity.Property(mr => mr.AwayScore).IsRequired();
            entity.Property(mr => mr.RecordedAt).IsRequired();

            entity.HasOne(mr => mr.Match)
                .WithOne(m => m.MatchResult)
                .HasForeignKey<MatchResult>(mr => mr.MatchId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Goal>(entity =>
        {
            entity.ToTable("Goals");
            entity.HasKey(g => g.Id);

            entity.Property(g => g.Minute).IsRequired();
            entity.Property(g => g.IsOwnGoal).IsRequired().HasDefaultValue(false);
            entity.Property(g => g.IsPenalty).IsRequired().HasDefaultValue(false);

            entity.HasIndex(g => g.MatchId);
            entity.HasIndex(g => new { g.MatchId, g.Minute });

            entity.HasOne(g => g.Match)
                .WithMany(m => m.Goals)
                .HasForeignKey(g => g.MatchId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(g => g.Player)
                .WithMany(p => p.Goals)
                .HasForeignKey(g => g.PlayerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(g => g.Team)
                .WithMany()
                .HasForeignKey(g => g.TeamId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Card>(entity =>
        {
            entity.ToTable("Cards");
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Type).HasConversion<int>();
            entity.Property(c => c.Minute).IsRequired();
            entity.Property(c => c.Reason).HasMaxLength(200);

            entity.HasIndex(c => c.MatchId);
            entity.HasIndex(c => new { c.MatchId, c.PlayerId });

            entity.HasOne(c => c.Match)
                .WithMany(m => m.Cards)
                .HasForeignKey(c => c.MatchId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(c => c.Player)
                .WithMany(p => p.Cards)
                .HasForeignKey(c => c.PlayerId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
