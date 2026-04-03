using EuropaLeagueAPI.Entities;
using EuropaLeagueAPI.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace EuropaLeagueAPI.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext db, CancellationToken cancellationToken = default)
    {
        if (!await db.Sponsors.AnyAsync(cancellationToken))
        {
            db.Sponsors.AddRange(
                new Sponsor
                {
                    Name = "NUBAN",
                    Category = SponsorCategory.Financial,
                    WebsiteUrl = null
                },
                new Sponsor
                {
                    Name = "ADIDAS",
                    Category = SponsorCategory.KitSupplier,
                    WebsiteUrl = "https://www.adidas.com"
                },
                new Sponsor
                {
                    Name = "HEINEKEN",
                    Category = SponsorCategory.Beverage,
                    WebsiteUrl = "https://www.heineken.com"
                },
                new Sponsor
                {
                    Name = "ALMACENES EXITO",
                    Category = SponsorCategory.Retail,
                    WebsiteUrl = "https://www.exito.com"
                });
        }

        if (!await db.Referees.AnyAsync(cancellationToken))
        {
            db.Referees.AddRange(
                new Referee { FirstName = "Michael", LastName = "Oliver", Nationality = "Inglaterra" },
                new Referee { FirstName = "Szymon", LastName = "Marciniak", Nationality = "Polonia" },
                new Referee { FirstName = "Felix", LastName = "Zwayer", Nationality = "Alemania" },
                new Referee { FirstName = "Clément", LastName = "Turpin", Nationality = "Francia" },
                new Referee { FirstName = "Slavko", LastName = "Vinčić", Nationality = "Eslovenia" },
                new Referee { FirstName = "Danny", LastName = "Makkelie", Nationality = "Países Bajos" },
                new Referee { FirstName = "Artur", LastName = "Soares Dias", Nationality = "Portugal" },
                new Referee { FirstName = "Jesús", LastName = "Gil Manzano", Nationality = "España" },
                new Referee { FirstName = "François", LastName = "Letexier", Nationality = "Francia" },
                new Referee { FirstName = "Daniel", LastName = "Siebert", Nationality = "Alemania" },
                new Referee { FirstName = "István", LastName = "Kovács", Nationality = "Rumanía" },
                new Referee { FirstName = "Espen", LastName = "Eskås", Nationality = "Noruega" },
                new Referee { FirstName = "Irfan", LastName = "Peljto", Nationality = "Bosnia y Herzegovina" },
                new Referee { FirstName = "Marco", LastName = "Guida", Nationality = "Italia" });
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
