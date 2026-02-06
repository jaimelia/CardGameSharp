using CardGame.Domain.Model.Decks;
using CardGame.Domain.Rules.Evaluators;

namespace CardGame.Domain.Builders;

public static class GamePresets
{
    public static Game HighNormal() =>
        new GamePreset(EvaluatorType.High, DeckType.NormalDeck).Build();

    public static Game LowNormal() =>
        new GamePreset(EvaluatorType.Low, DeckType.NormalDeck).Build();

    public static Game HighSmall() =>
        new GamePreset(EvaluatorType.High, DeckType.SmallDeck).Build();

    public static Game LowSmall() => new GamePreset(EvaluatorType.Low, DeckType.SmallDeck).Build();

    public static Game HighTest() => new GamePreset(EvaluatorType.High, DeckType.TestDeck).Build();

    public static Game LowTest() => new GamePreset(EvaluatorType.Low, DeckType.TestDeck).Build();
}
