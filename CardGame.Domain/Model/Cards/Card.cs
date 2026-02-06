namespace CardGame.Domain.Model.Cards;

public sealed record Card(Rank Rank, Suit Suit)
{
    public bool IsFaceUp { get; private set; } = false;

    public bool FlipCard()
    {
        return IsFaceUp = !IsFaceUp;
    }
}
