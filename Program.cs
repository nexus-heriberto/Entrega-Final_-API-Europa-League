using EuropaLeagueAPI.Data;
using Microsoft.EntityFrameworkCore;
using YourNamespace.Data;
using YourNamespace.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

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
    summary = "API REST para gestión de liga: equipos, patrocinadores, árbitros y vínculos equipo–patrocinador.",
    stack = new[] { ".NET 8+", "C#", "Entity Framework Core", "SQL Server", "Swagger" },
    frontend = "Angular + TypeScript (fase posterior)",
    patterns = new[] { "Inyección de dependencias", "DTOs", "EF Core Code First", "Relaciones N:M explícitas (TeamSponsor)" }
}));

app.MapControllers();

app.Run();
builder.Services.AddScoped<ITeamRepository, TeamRepository>();

builder.Services.AddScoped<ITeamService, TeamService>();
