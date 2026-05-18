using EuropaLeagueAPI.Entities;
using EuropaLeagueAPI.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace EuropaLeagueAPI.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext db, CancellationToken cancellationToken = default)
    {
        await SeedSponsorsAsync(db, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        await SeedTeamsAsync(db, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        await SeedTeamSponsorsAsync(db, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        await SeedTournamentAsync(db, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        await SeedTournamentTeamsAsync(db, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        await SeedRefereesAsync(db, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedSponsorsAsync(AppDbContext db, CancellationToken ct)
    {
        var existingNames = await db.Sponsors
            .Select(s => s.Name)
            .ToListAsync(ct);

        foreach (var (name, category, website) in LeagueSeedData.Sponsors)
        {
            if (existingNames.Contains(name, StringComparer.OrdinalIgnoreCase))
                continue;

            db.Sponsors.Add(new Sponsor
            {
                Name = name,
                Category = category,
                WebsiteUrl = website,
                CreatedAt = DateTime.UtcNow
            });
        }
    }

    private static async Task SeedTeamsAsync(AppDbContext db, CancellationToken ct)
    {
        var existingNames = await db.Teams
            .Select(t => t.Name)
            .ToListAsync(ct);

        foreach (var teamName in LeagueSeedData.BetPlayTeamNames)
        {
            if (existingNames.Contains(teamName, StringComparer.OrdinalIgnoreCase))
                continue;

            db.Teams.Add(new Team
            {
                Name = teamName,
                Country = LeagueSeedData.CountryColombia
            });
        }
    }

    private static async Task SeedTeamSponsorsAsync(AppDbContext db, CancellationToken ct)
    {
        var sponsors = await db.Sponsors.AsNoTracking().ToListAsync(ct);
        var teams = await db.Teams.AsNoTracking().ToListAsync(ct);
        var existingLinks = await db.TeamSponsors
            .Select(ts => new TeamSponsorKey(ts.TeamId, ts.SponsorId))
            .ToHashSetAsync(ct);

        foreach (var (sponsorName, teamNames) in LeagueSeedData.TeamSponsorLinks)
        {
            var sponsor = FindSponsor(sponsors, sponsorName);
            if (sponsor is null)
                continue;

            foreach (var teamName in teamNames)
            {
                var team = teams.FirstOrDefault(t =>
                    string.Equals(t.Name, teamName, StringComparison.OrdinalIgnoreCase));
                if (team is null)
                    continue;

                var linkKey = new TeamSponsorKey(team.Id, sponsor.Id);
                if (existingLinks.Contains(linkKey))
                    continue;

                db.TeamSponsors.Add(new TeamSponsor
                {
                    TeamId = team.Id,
                    SponsorId = sponsor.Id,
                    AssociatedFrom = DateTime.UtcNow
                });

                existingLinks.Add(linkKey);
            }
        }
    }

    private static async Task SeedTournamentAsync(AppDbContext db, CancellationToken ct)
    {
        var exists = await db.Tournaments.AnyAsync(
            t => t.Name == LeagueSeedData.TournamentName && t.Season == LeagueSeedData.TournamentSeason,
            ct);

        if (exists)
            return;

        db.Tournaments.Add(new Tournament
        {
            Name = LeagueSeedData.TournamentName,
            Season = LeagueSeedData.TournamentSeason,
            Country = LeagueSeedData.CountryColombia,
            StartDate = new DateOnly(2026, 1, 15),
            EndDate = new DateOnly(2026, 12, 15),
            Status = TournamentStatus.Active,
            CreatedAt = DateTime.UtcNow
        });
    }

    private static async Task SeedTournamentTeamsAsync(AppDbContext db, CancellationToken ct)
    {
        var tournament = await db.Tournaments.FirstOrDefaultAsync(
            t => t.Name == LeagueSeedData.TournamentName && t.Season == LeagueSeedData.TournamentSeason,
            ct);

        if (tournament is null)
            return;

        var teams = await db.Teams
            .Where(t => LeagueSeedData.BetPlayTeamNames.Contains(t.Name))
            .ToListAsync(ct);

        var registeredTeamIds = await db.TournamentTeams
            .Where(tt => tt.TournamentId == tournament.Id)
            .Select(tt => tt.TeamId)
            .ToListAsync(ct);

        foreach (var team in teams)
        {
            if (registeredTeamIds.Contains(team.Id))
                continue;

            db.TournamentTeams.Add(new TournamentTeam
            {
                TournamentId = tournament.Id,
                TeamId = team.Id,
                RegisteredAt = DateTime.UtcNow
            });
        }
    }

    private static Sponsor? FindSponsor(List<Sponsor> sponsors, string sponsorName)
    {
        var sponsor = sponsors.FirstOrDefault(s =>
            string.Equals(s.Name, sponsorName, StringComparison.OrdinalIgnoreCase));

        if (sponsor is not null)
            return sponsor;

        if (string.Equals(sponsorName, "NUBANK", StringComparison.OrdinalIgnoreCase))
        {
            return sponsors.FirstOrDefault(s =>
                string.Equals(s.Name, "NUBAN", StringComparison.OrdinalIgnoreCase));
        }

        return null;
    }

    private static async Task SeedRefereesAsync(AppDbContext db, CancellationToken ct)
    {
        if (await db.Referees.AnyAsync(ct))
            return;

        db.Referees.AddRange(
            new Referee { FirstName = "Andrés", LastName = "Roldán", Nationality = "Colombia" },
            new Referee { FirstName = "Wilmar", LastName = "Roldán", Nationality = "Colombia" },
            new Referee { FirstName = "Néstor", LastName = "Pitana", Nationality = "Argentina" },
            new Referee { FirstName = "Facundo", LastName = "Tello", Nationality = "Argentina" },
            new Referee { FirstName = "Darío", LastName = "Bustos", Nationality = "Argentina" },
            new Referee { FirstName = "Piero", LastName = "Maza", Nationality = "Chile" },
            new Referee { FirstName = "Cristián", LastName = "Gariboldi", Nationality = "Chile" },
            new Referee { FirstName = "Eber", LastName = "Vigilarte", Nationality = "Perú" },
            new Referee { FirstName = "Kevin", LastName = "Castro", Nationality = "Colombia" },
            new Referee { FirstName = "Carlos", LastName = "Ortega", Nationality = "Colombia" },
            new Referee { FirstName = "John", LastName = "Pereda", Nationality = "Colombia" },
            new Referee { FirstName = "Jhon", LastName = "Tabares", Nationality = "Colombia" },
            new Referee { FirstName = "Mario", LastName = "Herrera", Nationality = "Colombia" },
            new Referee { FirstName = "Nicolás", LastName = "Laverni", Nationality = "Argentina" });
    }

    private readonly record struct TeamSponsorKey(int TeamId, int SponsorId);
}
