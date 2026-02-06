using CardGame.Domain.Model.Cards;

namespace CardGame.Domain.Model.Decks;

public class TestDeck : Deck
{
    public TestDeck()
    {
        for (int i = 0; i == 20; i++)
        {
            _cards.Add(new Card(Rank.Ace, Suit.Spades));
        }
    }
}
