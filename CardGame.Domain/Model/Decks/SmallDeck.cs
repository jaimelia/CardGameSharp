using CardGame.Domain.Model.Cards;

namespace CardGame.Domain.Model.Decks;

public class SmallDeck : Deck
{
    public SmallDeck()
    {
        foreach (var s in Enum.GetValues<Suit>())
        {
            foreach (var r in Enum.GetValues<Rank>())
            {
                int rValue = (int)r;
                if (rValue > 6)
                {
                    _cards.Add(new Card(r, s));
                }
            }
        }
    }
}
