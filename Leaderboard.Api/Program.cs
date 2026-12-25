using Leaderboard.Api.Data;
using Leaderboard.Api.Endpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// PostgreSQL connection is supplied through an environment variable:
// ConnectionStrings__DefaultConnection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Missing database connection string. Set ConnectionStrings__DefaultConnection.");
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Keep the current frontend integration working. CORS is not authentication:
// the API remains publicly callable, just like the previous backend.
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.UseCors("Frontend");

// Apply schema changes manually with `dotnet ef database update` using Neon's
// direct connection string. The API runtime can then use Neon's pooled connection.

app.MapGet("/", () => Results.Ok(new
{
    name = "Leaderboard API",
    status = "running",
    version = "2.0"
}));

// Render can use this endpoint as its health-check path.
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapLeaderboardEndpoints();

app.Run();
