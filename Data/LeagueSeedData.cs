using EuropaLeagueAPI.Entities.Enums;

namespace EuropaLeagueAPI.Data;

/// <summary>Datos estáticos Liga BetPlay Dimayor (Colombia) para Fase 5.1.</summary>
public static class LeagueSeedData
{
    public const string CountryColombia = "Colombia";

    public const string TournamentName = "Liga BetPlay Dimayor";
    public const string TournamentSeason = "2026-I";

    /// <summary>20 clubes de la Liga BetPlay Dimayor.</summary>
    public static readonly string[] BetPlayTeamNames =
    [
        "Atlético Nacional",
        "Millonarios",
        "América de Cali",
        "Deportivo Cali",
        "Junior",
        "Independiente Medellín",
        "Independiente Santa Fe",
        "Once Caldas",
        "Deportes Tolima",
        "Águilas Doradas",
        "La Equidad",
        "Fortaleza CEIF",
        "Envigado",
        "Atlético Bucaramanga",
        "Deportivo Pereira",
        "Patriotas",
        "Jaguares de Córdoba",
        "Alianza Valledupar",
        "Boyacá Chicó",
        "Unión Magdalena"
    ];

    public static readonly (string Name, SponsorCategory Category, string? Website)[] Sponsors =
    [
        ("NUBANK", SponsorCategory.Financial, "https://www.nubank.com.co"),
        ("ADIDAS", SponsorCategory.KitSupplier, "https://www.adidas.co"),
        ("HEINEKEN", SponsorCategory.Beverage, "https://www.heineken.com"),
        ("ALMACENES EXITO", SponsorCategory.Retail, "https://www.exito.com")
    ];

    /// <summary>Vínculos patrocinador → equipos (nombres exactos).</summary>
    public static readonly (string SponsorName, string[] TeamNames)[] TeamSponsorLinks =
    [
        ("ADIDAS", ["Atlético Nacional", "Millonarios", "Independiente Santa Fe", "Junior"]),
        ("HEINEKEN", ["América de Cali", "Deportivo Cali", "Deportes Tolima", "Once Caldas"]),
        ("NUBANK", ["Independiente Medellín", "Atlético Bucaramanga", "Deportivo Pereira", "Águilas Doradas"]),
        ("ALMACENES EXITO", ["La Equidad", "Fortaleza CEIF", "Envigado", "Patriotas", "Jaguares de Córdoba", "Alianza Valledupar", "Boyacá Chicó", "Unión Magdalena"])
    ];
}
