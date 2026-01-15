using NbaCardGame.Server.Components;
using NbaCardGame.Server.Data.AzureTables;
using NbaCardGame.Server.Data.NbaPlayerData;
using NbaCardGame.Server.Features.Game;
using NbaCardGame.Server.Features.Rooms;
using System.Globalization;
using Microsoft.AspNetCore.Localization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddControllers();

builder.Services.AddSignalR(options =>
{
    options.ClientTimeoutInterval = TimeSpan.FromSeconds(60);
    options.KeepAliveInterval = TimeSpan.FromSeconds(15);
    options.HandshakeTimeout = TimeSpan.FromSeconds(30);
});

// Localization
builder.Services.AddLocalization();
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[] { new CultureInfo("en"), new CultureInfo("es") };
    options.DefaultRequestCulture = new RequestCulture("en");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});

// Application Insights
builder.Services.AddApplicationInsightsTelemetry(options =>
{
    options.ConnectionString = builder.Configuration["ApplicationInsights:ConnectionString"];
});

// Azure Table Storage
builder.Services.AddSingleton<ITableStorageClient, TableStorageClient>();

// NBA Player Data
builder.Services.AddSingleton<INbaPlayersSeeder, NbaPlayersSeeder>();

// Room Management
builder.Services.AddScoped<IRoomService, RoomService>();

// Game Management
builder.Services.AddScoped<IGameService, GameService>();
builder.Services.AddScoped<ICardDeckService, CardDeckService>();

// Background Services
builder.Services.AddHostedService<RoomCleanupService>();

var app = builder.Build();

// Load NBA players on startup
var playersSeeder = app.Services.GetRequiredService<INbaPlayersSeeder>();
var playerCount = playersSeeder.GetAllPlayers().Count;
app.Logger.LogInformation("NBA Card Game initialized with {PlayerCount} players", playerCount);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseRequestLocalization();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapHub<RoomHub>("/roomhub");

app.Run();
