using CardGame.Domain.Model.Cards;

namespace CardGame.Domain.Model.Decks;

public class NormalDeck : Deck
{
    public NormalDeck()
    {
        foreach (var s in Enum.GetValues<Suit>())
        {
            foreach (var r in Enum.GetValues<Rank>())
            {
                _cards.Add(new Card(r, s));
            }
        }
    }
}
