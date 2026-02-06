namespace CardGame.Domain.Model.Decks;

public class DeckFactory
{
    public static Deck MakeDeck(DeckType type) =>
        type switch
        {
            DeckType.SmallDeck => new SmallDeck(),
            DeckType.NormalDeck => new NormalDeck(),
            DeckType.TestDeck => new TestDeck(),
            _ => throw new ArgumentOutOfRangeException(
                nameof(type),
                type,
                "Unknow type expression"
            ),
        };
}
