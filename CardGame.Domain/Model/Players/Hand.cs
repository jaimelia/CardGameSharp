using CardGame.Domain.Model.Cards;

namespace CardGame.Domain.Model.Players;

public class Hand
{
    private readonly List<Card> _cards = [];
    public IReadOnlyList<Card> Card => _cards;

    public Hand() { }

    public void AddCard(Card card)
    {
        _cards.Add(card);
    }

    public Card RemoveCard(int index)
    {
        if (index < 0 || index >= _cards.Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        var card = _cards[index];
        _cards.RemoveAt(index);
        return card;
    }

    public Card GetCard(int index)
    {
        if (index < 0 || index >= _cards.Count)
            throw new ArgumentOutOfRangeException(nameof(index));
        return _cards[index];
    }
}
