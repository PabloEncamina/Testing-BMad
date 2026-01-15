using NbaCardGame.Server.Shared.Models;
using System.Text.Json;

namespace NbaCardGame.Server.Data.NbaPlayerData;

public interface INbaPlayersSeeder
{
    IReadOnlyList<NbaCard> GetAllPlayers();
}

public class NbaPlayersSeeder : INbaPlayersSeeder
{
    private readonly ILogger<NbaPlayersSeeder> _logger;
    private readonly List<NbaCard> _players = new();

    public NbaPlayersSeeder(ILogger<NbaPlayersSeeder> logger)
    {
        _logger = logger;
        LoadPlayers();
    }

    private void LoadPlayers()
    {
        try
        {
            var jsonPath = Path.Combine(AppContext.BaseDirectory, "Data", "NbaPlayerData", "nba-players.json");
            var jsonContent = File.ReadAllText(jsonPath);
            var players = JsonSerializer.Deserialize<List<NbaCard>>(jsonContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (players != null)
            {
                _players.AddRange(players);
                _logger.LogInformation("Loaded {PlayerCount} NBA players from JSON", _players.Count);
            }
            else
            {
                _logger.LogWarning("NBA players JSON deserialized to null");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load NBA players from JSON");
        }
    }

    public IReadOnlyList<NbaCard> GetAllPlayers() => _players.AsReadOnly();
}
