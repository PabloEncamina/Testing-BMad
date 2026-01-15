using NbaCardGame.Server.Shared.Models;
using System.Runtime.InteropServices;

namespace NbaCardGame.Server.Features.Game;

public interface ICardDeckService
{
    List<NbaCard> ShuffleDeck(List<NbaCard> cards);
    NbaCard DrawCard(List<NbaCard> deck);
}

public class CardDeckService : ICardDeckService
{
    public List<NbaCard> ShuffleDeck(List<NbaCard> cards)
    {
        if (cards.Count == 0)
            return new List<NbaCard>();

        var shuffled = new List<NbaCard>(cards);
        Random.Shared.Shuffle(CollectionsMarshal.AsSpan(shuffled));
        return shuffled;
    }

    public NbaCard DrawCard(List<NbaCard> deck)
    {
        if (deck.Count == 0)
            throw new DeckEmptyException("Cannot draw card from empty deck");

        var card = deck[0];
        deck.RemoveAt(0);
        return card;
    }
}

public class DeckEmptyException : Exception
{
    public DeckEmptyException(string message) : base(message)
    {
    }
}
