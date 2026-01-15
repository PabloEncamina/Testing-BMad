using Bunit;
using NbaCardGame.Server.Components.Shared;
using NbaCardGame.Server.Shared.Models;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace NbaCardGame.Tests.Components;

public class CardDisplayTests : Bunit.TestContext
{
    [Fact]
    public void CardDisplay_WithoutCard_ShowsNoCard()
    {
        // Arrange & Act
        var cut = RenderComponent<CardDisplay>(parameters => parameters
            .Add(p => p.Card, null)
            .Add(p => p.IsRevealed, false));

        // Assert
        Assert.Contains("No Card", cut.Markup);
    }

    [Fact]
    public void CardDisplay_NotRevealed_ShowsBlurredWithOverlay()
    {
        // Arrange
        var card = CreateTestCard();

        // Act
        var cut = RenderComponent<CardDisplay>(parameters => parameters
            .Add(p => p.Card, card)
            .Add(p => p.IsRevealed, false));

        // Assert
        Assert.Contains("blurred", cut.Markup);
        Assert.Contains("Tap & Hold to View", cut.Markup);
    }

    [Fact]
    public void CardDisplay_Revealed_ShowsCardContentWithoutOverlay()
    {
        // Arrange
        var card = CreateTestCard();

        // Act
        var cut = RenderComponent<CardDisplay>(parameters => parameters
            .Add(p => p.Card, card)
            .Add(p => p.IsRevealed, true));

        // Assert
        Assert.Contains("revealed", cut.Markup);
        Assert.Contains("LeBron James", cut.Markup);
        Assert.DoesNotContain("Tap & Hold to View", cut.Markup);
    }

    [Fact]
    public void CardDisplay_WithCard_DisplaysPlayerName()
    {
        // Arrange
        var card = CreateTestCard();

        // Act
        var cut = RenderComponent<CardDisplay>(parameters => parameters
            .Add(p => p.Card, card)
            .Add(p => p.IsRevealed, true));

        // Assert
        var playerName = cut.Find(".player-name");
        Assert.Equal("LeBron James", playerName.TextContent);
    }

    [Fact]
    public void CardDisplay_WithoutPhotoUrl_ShowsInitialsPlaceholder()
    {
        // Arrange
        var card = CreateTestCard();
        card.PhotoUrl = string.Empty;

        // Act
        var cut = RenderComponent<CardDisplay>(parameters => parameters
            .Add(p => p.Card, card)
            .Add(p => p.IsRevealed, true));

        // Assert
        var placeholder = cut.Find(".photo-placeholder");
        Assert.Contains("LJ", placeholder.TextContent); // LeBron James -> LJ
    }

    [Fact]
    public void CardDisplay_WithPhotoUrl_ShowsImage()
    {
        // Arrange
        var card = CreateTestCard();
        card.PhotoUrl = "https://example.com/lebron.jpg";

        // Act
        var cut = RenderComponent<CardDisplay>(parameters => parameters
            .Add(p => p.Card, card)
            .Add(p => p.IsRevealed, true));

        // Assert
        var img = cut.Find(".player-photo img");
        Assert.Equal("https://example.com/lebron.jpg", img.GetAttribute("src"));
        Assert.Equal("LeBron James", img.GetAttribute("alt"));
    }

    [Fact]
    public void CardDisplay_ShowsCorrectStatLabel_PPG()
    {
        // Arrange
        var card = CreateTestCard();

        // Act
        var cut = RenderComponent<CardDisplay>(parameters => parameters
            .Add(p => p.Card, card)
            .Add(p => p.ActiveStat, "PPG")
            .Add(p => p.IsRevealed, true));

        // Assert
        var statLabel = cut.Find(".stat-label");
        Assert.Equal("Points Per Game", statLabel.TextContent);
    }

    [Fact]
    public void CardDisplay_ShowsCorrectStatValue_PPG()
    {
        // Arrange
        var card = CreateTestCard();

        // Act
        var cut = RenderComponent<CardDisplay>(parameters => parameters
            .Add(p => p.Card, card)
            .Add(p => p.ActiveStat, "PPG")
            .Add(p => p.IsRevealed, true));

        // Assert
        var statValue = cut.Find(".stat-value");
        // Accept both decimal formats (. or ,) for culture compatibility
        Assert.True(statValue.TextContent == "27.2" || statValue.TextContent == "27,2", 
            $"Expected '27.2' or '27,2', got '{statValue.TextContent}'");
    }

    [Fact]
    public void CardDisplay_ShowsCorrectStatValue_FGPercent()
    {
        // Arrange
        var card = CreateTestCard();

        // Act
        var cut = RenderComponent<CardDisplay>(parameters => parameters
            .Add(p => p.Card, card)
            .Add(p => p.ActiveStat, "FGPercent")
            .Add(p => p.IsRevealed, true));

        // Assert
        var statValue = cut.Find(".stat-value");
        // Accept both decimal formats (. or ,) for culture compatibility
        Assert.True(statValue.TextContent == "50.5%" || statValue.TextContent == "50,5%",
            $"Expected '50.5%' or '50,5%', got '{statValue.TextContent}'");
    }

    [Fact]
    public void CardDisplay_PointerDown_TriggersOnRevealStartAfter300ms()
    {
        // Arrange
        var card = CreateTestCard();
        var revealStartCalled = false;

        var cut = RenderComponent<CardDisplay>(parameters => parameters
            .Add(p => p.Card, card)
            .Add(p => p.IsRevealed, false)
            .Add(p => p.OnRevealStart, EventCallback.Factory.Create(this, () => revealStartCalled = true)));

        var cardDiv = cut.Find(".card-display");

        // Act
        cardDiv.PointerDown();
        Thread.Sleep(350); // Wait for 300ms timer + buffer

        // Assert
        Assert.True(revealStartCalled, "OnRevealStart should be called after 300ms hold");
    }

    [Fact]
    public void CardDisplay_PointerUpBeforeDelay_DoesNotTriggerRevealStart()
    {
        // Arrange
        var card = CreateTestCard();
        var revealStartCalled = false;
        var revealEndCalled = false;

        var cut = RenderComponent<CardDisplay>(parameters => parameters
            .Add(p => p.Card, card)
            .Add(p => p.IsRevealed, false)
            .Add(p => p.OnRevealStart, EventCallback.Factory.Create(this, () => revealStartCalled = true))
            .Add(p => p.OnRevealEnd, EventCallback.Factory.Create(this, () => revealEndCalled = true)));

        var cardDiv = cut.Find(".card-display");

        // Act
        cardDiv.PointerDown();
        Thread.Sleep(100); // Release before 300ms
        cardDiv.PointerUp();

        // Assert
        Assert.False(revealStartCalled, "OnRevealStart should not be called if released early");
        Assert.True(revealEndCalled, "OnRevealEnd should be called on pointer up");
    }

    private NbaCard CreateTestCard()
    {
        return new NbaCard
        {
            Name = "LeBron James",
            PPG = 27.2,
            RPG = 7.5,
            APG = 7.4,
            SPG = 1.5,
            ThreePM = 2.1,
            FGPercent = 50.5,
            PhotoUrl = string.Empty
        };
    }
}
