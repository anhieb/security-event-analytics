using SecurityEventAnalytics.Api.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Repository: vorerst In-Memory, später PostgreSQL
builder.Services.AddSingleton<ISecurityEventRepository, SecurityEventMemoryRepository>();

var app = builder.Build();

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();
