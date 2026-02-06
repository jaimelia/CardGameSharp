using CardGame.Domain.Model.Cards;

namespace CardGame.Domain.Model.Players;

public class Player(string name)
{
    private readonly Hand _hand = new();

    public string Name { get; } = name;

    public void AddCardToHand(Card card) => _hand.AddCard(card);

    public Card RemoveHandCard(int index) => _hand.RemoveCard(index);

    public Card GetHandCard(int index) => _hand.GetCard(index);
}
