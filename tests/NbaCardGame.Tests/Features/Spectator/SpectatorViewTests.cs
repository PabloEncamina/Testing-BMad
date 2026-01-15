using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Moq;
using NbaCardGame.Server.Features.Game;
using NbaCardGame.Server.Features.Game.Models;
using NbaCardGame.Server.Features.Spectator;
using NbaCardGame.Server.Shared.Models;
using Xunit;

namespace NbaCardGame.Tests.Features.Spectator;

public class SpectatorViewTests : Bunit.TestContext
{
    private readonly Mock<IGameService> _mockGameService;
    private readonly Mock<IStringLocalizer<NbaCardGame.Server.Resources.SharedResources>> _localizerMock;

    public SpectatorViewTests()
    {
        _mockGameService = new Mock<IGameService>();
        _localizerMock = new Mock<IStringLocalizer<NbaCardGame.Server.Resources.SharedResources>>();
        
        // Setup localizer defaults
        _localizerMock.Setup(l => l["SpectatorView"]).Returns(new LocalizedString("SpectatorView", "Spectator View"));
        _localizerMock.Setup(l => l["Loading"]).Returns(new LocalizedString("Loading", "Loading"));
        _localizerMock.Setup(l => l["RoomCodeLabel"]).Returns(new LocalizedString("RoomCodeLabel", "Room Code"));
        _localizerMock.Setup(l => l["ActiveStat"]).Returns(new LocalizedString("ActiveStat", "Active Stat"));
        _localizerMock.Setup(l => l["NowPlaying"]).Returns(new LocalizedString("NowPlaying", "Now Playing"));
        _localizerMock.Setup(l => l["ChangesRemaining"]).Returns(new LocalizedString("ChangesRemaining", "Changes Remaining"));
        _localizerMock.Setup(l => l["StatusReady"]).Returns(new LocalizedString("StatusReady", "Ready"));
        _localizerMock.Setup(l => l["PhaseCardChanges"]).Returns(new LocalizedString("PhaseCardChanges", "Card Changes"));
        
        Services.AddSingleton(_mockGameService.Object);
        Services.AddSingleton(_localizerMock.Object);
    }

    [Fact]
    public void SpectatorView_ShowsLoadingState_WhenGameStateIsNull()
    {
        // Arrange
        _mockGameService.Setup(gs => gs.GetGameStateAsync(It.IsAny<string>()))
            .ReturnsAsync((GameState?)null);

        // Act
        var cut = RenderComponent<SpectatorView>(parameters => parameters
            .Add(p => p.RoomCode, "TEST-1234"));

        // Assert
        var loadingIndicator = cut.Find(".spinner-border");
        Assert.NotNull(loadingIndicator);
    }

    [Fact]
    public async Task SpectatorView_DisplaysAllPlayers_WhenGameStateLoaded()
    {
        // Arrange
        var gameState = CreateTestGameState();
        _mockGameService.Setup(gs => gs.GetGameStateAsync("TEST-1234"))
            .ReturnsAsync(gameState);

        // Act
        var cut = RenderComponent<SpectatorView>(parameters => parameters
            .Add(p => p.RoomCode, "TEST-1234"));

        await Task.Delay(100); // Wait for async load

        // Assert
        var playerCards = cut.FindAll(".player-card-container");
        Assert.Equal(2, playerCards.Count);
    }

    [Fact]
    public async Task SpectatorView_HighlightsCurrentPlayer_WithPulseBorder()
    {
        // Arrange
        var gameState = CreateTestGameState();
        _mockGameService.Setup(gs => gs.GetGameStateAsync("TEST-1234"))
            .ReturnsAsync(gameState);

        // Act
        var cut = RenderComponent<SpectatorView>(parameters => parameters
            .Add(p => p.RoomCode, "TEST-1234"));

        await Task.Delay(100);

        // Assert
        var currentPlayerCard = cut.Find(".player-card-container.current-player");
        Assert.NotNull(currentPlayerCard);
    }

    [Fact]
    public async Task SpectatorView_DisplaysPhaseAndActiveStat()
    {
        // Arrange
        var gameState = CreateTestGameState();
        _mockGameService.Setup(gs => gs.GetGameStateAsync("TEST-1234"))
            .ReturnsAsync(gameState);

        // Act
        var cut = RenderComponent<SpectatorView>(parameters => parameters
            .Add(p => p.RoomCode, "TEST-1234"));

        await Task.Delay(100);

        // Assert
        var phaseIndicator = cut.Find(".phase-indicator");
        Assert.Contains("PPG", phaseIndicator.TextContent);
    }

    [Fact]
    public async Task SpectatorView_ShowsAllCardsWithoutBlur()
    {
        // Arrange
        var gameState = CreateTestGameState();
        _mockGameService.Setup(gs => gs.GetGameStateAsync("TEST-1234"))
            .ReturnsAsync(gameState);

        // Act
        var cut = RenderComponent<SpectatorView>(parameters => parameters
            .Add(p => p.RoomCode, "TEST-1234"));

        await Task.Delay(100);

        // Assert - All cards visible (no blur class)
        var cardInfoElements = cut.FindAll(".card-info");
        Assert.Equal(2, cardInfoElements.Count);
        Assert.All(cardInfoElements, element => 
            Assert.DoesNotContain("blurred", element.ClassName));
    }

    [Fact]
    public void SpectatorView_DoesNotApplyObsMode_ByDefault()
    {
        // Arrange
        var gameState = CreateTestGameState();
        _mockGameService.Setup(gs => gs.GetGameStateAsync("TEST-1234"))
            .ReturnsAsync(gameState);

        // Act
        var cut = RenderComponent<SpectatorView>(parameters => parameters
            .Add(p => p.RoomCode, "TEST-1234"));

        // Assert - No OBS mode by default
        var container = cut.Find(".spectator-container");
        Assert.DoesNotContain("obs-mode", container.ClassName);
    }

    [Fact]
    public async Task SpectatorView_RendersPlayerNames_InAllModes()
    {
        // Arrange
        var gameState = CreateTestGameState();
        _mockGameService.Setup(gs => gs.GetGameStateAsync("TEST-1234"))
            .ReturnsAsync(gameState);

        // Act
        var cut = RenderComponent<SpectatorView>(parameters => parameters
            .Add(p => p.RoomCode, "TEST-1234"));

        await Task.Delay(100);

        // Assert - Verify player names are present
        var playerHeaders = cut.FindAll(".player-header h4");
        Assert.Equal(2, playerHeaders.Count);
        Assert.Contains(playerHeaders, h => h.TextContent.Contains("Player1"));
        Assert.Contains(playerHeaders, h => h.TextContent.Contains("Player2"));
    }

    private GameState CreateTestGameState()
    {
        var player1 = new PlayerState
        {
            Name = "Player1",
            RemainingChanges = 2,
            IsReady = false,
            Cards = new List<NbaCard>
            {
                new NbaCard
                {
                    Name = "LeBron James",
                    PhotoUrl = "",
                    PPG = 25.4,
                    RPG = 7.9,
                    APG = 7.2,
                    SPG = 1.3,
                    ThreePM = 2.1,
                    FGPercent = 52.4
                }
            }
        };

        var player2 = new PlayerState
        {
            Name = "Player2",
            RemainingChanges = 3,
            IsReady = false,
            Cards = new List<NbaCard>
            {
                new NbaCard
                {
                    Name = "Stephen Curry",
                    PhotoUrl = "",
                    PPG = 29.1,
                    RPG = 5.5,
                    APG = 6.3,
                    SPG = 1.6,
                    ThreePM = 4.8,
                    FGPercent = 48.2
                }
            }
        };

        return new GameState
        {
            RoomCode = "TEST-1234",
            CurrentPhase = GamePhase.CardChanges,
            CurrentPlayerIndex = 0,
            ActiveStat = "PPG",
            Players = new List<PlayerState> { player1, player2 },
            DeckRemaining = new List<NbaCard>(),
            LastActivity = DateTime.UtcNow,
            IsCompleted = false
        };
    }
}
