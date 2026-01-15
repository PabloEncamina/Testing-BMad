using NbaCardGame.Server.Features.Game;
using NbaCardGame.Server.Shared.Models;

namespace NbaCardGame.Tests.Features.Game;

public class CardDeckServiceTests
{
    [Fact]
    public void ShuffleDeck_WithValidCards_ReturnsShuffledList()
    {
        // Arrange
        var sut = new CardDeckService();
        var cards = CreateTestCards(10);
        var originalOrder = cards.Select(c => c.Name).ToList();

        // Act
        var shuffled = sut.ShuffleDeck(cards);

        // Assert
        Assert.Equal(cards.Count, shuffled.Count);
        Assert.All(cards, card => Assert.Contains(card, shuffled));
        
        // Verify shuffle actually changed order (probabilidad ~1/3628800 de falso negativo)
        var shuffledOrder = shuffled.Select(c => c.Name).ToList();
        Assert.NotEqual(originalOrder, shuffledOrder);
    }

    [Fact]
    public void ShuffleDeck_WithEmptyList_ReturnsEmptyList()
    {
        // Arrange
        var sut = new CardDeckService();
        var emptyCards = new List<NbaCard>();

        // Act
        var shuffled = sut.ShuffleDeck(emptyCards);

        // Assert
        Assert.Empty(shuffled);
    }

    [Fact]
    public void DrawCard_WithCardsInDeck_RemovesAndReturnsFirstCard()
    {
        // Arrange
        var sut = new CardDeckService();
        var deck = CreateTestCards(5);
        var firstCard = deck[0];
        var originalCount = deck.Count;

        // Act
        var drawnCard = sut.DrawCard(deck);

        // Assert
        Assert.Equal(firstCard.Name, drawnCard.Name);
        Assert.Equal(originalCount - 1, deck.Count);
        Assert.DoesNotContain(firstCard, deck);
    }

    [Fact]
    public void DrawCard_WithEmptyDeck_ThrowsDeckEmptyException()
    {
        // Arrange
        var sut = new CardDeckService();
        var emptyDeck = new List<NbaCard>();

        // Act & Assert
        var exception = Assert.Throws<DeckEmptyException>(() => sut.DrawCard(emptyDeck));
        Assert.Equal("Cannot draw card from empty deck", exception.Message);
    }

    [Fact]
    public void DrawCard_MultipleCalls_DrawsDifferentCards()
    {
        // Arrange
        var sut = new CardDeckService();
        var deck = CreateTestCards(3);
        
        // Act
        var card1 = sut.DrawCard(deck);
        var card2 = sut.DrawCard(deck);
        var card3 = sut.DrawCard(deck);

        // Assert
        Assert.NotEqual(card1.Name, card2.Name);
        Assert.NotEqual(card2.Name, card3.Name);
        Assert.NotEqual(card1.Name, card3.Name);
        Assert.Empty(deck);
    }

    [Fact]
    public void ShuffleDeck_NoDuplicates_NFR34Compliance()
    {
        // Arrange
        var sut = new CardDeckService();
        var cards = CreateTestCards(50);

        // Act
        var shuffled = sut.ShuffleDeck(cards);

        // Assert - NFR34: No duplicates within same game
        var uniqueNames = shuffled.Select(c => c.Name).Distinct().ToList();
        Assert.Equal(shuffled.Count, uniqueNames.Count);
    }

    private List<NbaCard> CreateTestCards(int count)
    {
        var cards = new List<NbaCard>();
        for (int i = 0; i < count; i++)
        {
            cards.Add(new NbaCard
            {
                Name = $"Player {i + 1}",
                PPG = 20.0 + i,
                RPG = 5.0 + i * 0.5,
                APG = 4.0 + i * 0.3,
                SPG = 1.5,
                ThreePM = 2.0,
                FGPercent = 45.0 + i
            });
        }
        return cards;
    }
}
