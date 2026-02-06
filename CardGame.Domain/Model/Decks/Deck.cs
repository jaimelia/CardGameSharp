using CardGame.Domain.Model.Cards;

namespace CardGame.Domain.Model.Decks;

public class Deck
{
    protected readonly List<Card> _cards = [];
    public IReadOnlyList<Card> Cards => _cards;

    public void ReturnCard(Card card)
    {
        _cards.Add(card);
    }

    public Card DealCard()
    {
        Card dealtCard = _cards[0];
        _cards.RemoveAt(0);
        return dealtCard;
    }

    public void Shuffle()
    {
        var rng = Random.Shared;
        for (int i = _cards.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1); // 0..i
            (_cards[i], _cards[j]) = (_cards[j], _cards[i]);
        }
    }
}
