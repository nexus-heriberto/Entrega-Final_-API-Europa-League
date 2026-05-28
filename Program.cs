using EuropaLeagueAPI.Data;
using EuropaLeagueAPI.Interfaces;
using EuropaLeagueAPI.Repositories;
using EuropaLeagueAPI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAutoMapper(typeof(Program).Assembly);

builder.Services.AddScoped<ITeamRepository, TeamRepository>();
builder.Services.AddScoped<ITeamService, TeamService>();
builder.Services.AddScoped<IRefereeRepository, RefereeRepository>();
builder.Services.AddScoped<IRefereeService, RefereeService>();
builder.Services.AddScoped<IPlayerRepository, PlayerRepository>();
builder.Services.AddScoped<IPlayerService, PlayerService>();
builder.Services.AddScoped<ITournamentRepository, TournamentRepository>();
builder.Services.AddScoped<ITournamentService, TournamentService>();
builder.Services.AddScoped<IMatchRepository, MatchRepository>();
builder.Services.AddScoped<IMatchService, MatchService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DbInitializer.SeedAsync(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapGet("/api/meta", () => Results.Ok(new
{
    title = "API Liga Deportiva — Sports League API",
    summary = "API REST para gestión de liga: equipos, jugadores, torneos, partidos, patrocinadores y árbitros.",
    stack = new[] { ".NET 10", "C#", "Entity Framework Core", "SQL Server", "Swagger", "AutoMapper" },
    frontend = "Angular + TypeScript (fase posterior)",
    phase6Modules = new[] { "Team", "Referee", "Player", "Tournament", "Match" },
    patterns = new[] { "Inyección de dependencias", "DTOs", "Repository Pattern", "Service Layer", "AutoMapper", "EF Core Code First" }
}));

app.MapControllers();

app.Run();
