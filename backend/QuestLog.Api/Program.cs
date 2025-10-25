using Microsoft.EntityFrameworkCore;
using QuestLog.Api.Endpoints;
using QuestLog.Api.Middleware;
using QuestLog.Application.Interfaces;
using QuestLog.Application.Services;
using QuestLog.Infrastructure.Data;
using QuestLog.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddOpenApi();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Configure SQLite
var dbPath = Path.Combine(builder.Environment.ContentRootPath, "questlog.db");
builder.Services.AddDbContext<QuestLogDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

// Register repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IQuestRepository, QuestRepository>();
builder.Services.AddScoped<IAchievementRepository, AchievementRepository>();

// Register services
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<QuestService>();
builder.Services.AddScoped<StatsService>();
builder.Services.AddScoped<RewardService>();
builder.Services.AddScoped<StreakService>();
builder.Services.AddScoped<AchievementService>();

var app = builder.Build();

// Apply migrations and ensure database is created
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<QuestLogDbContext>();
    dbContext.Database.EnsureCreated();
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();

// Use device authentication middleware
app.UseDeviceAuth();

// Map endpoints
app.MapUserEndpoints();
app.MapQuestEndpoints();
app.MapStatsEndpoints();
app.MapAchievementEndpoints();

app.Run();
