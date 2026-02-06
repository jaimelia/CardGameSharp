using CardGame.Domain.Model.Decks;
using CardGame.Domain.Rules.Evaluators;

namespace CardGame.Domain.Builders;

public sealed class GamePreset(EvaluatorType _eType, DeckType _dType)
{
    public Game Build() =>
        new(EvaluatorFactory.MakeEvaluator(_eType), DeckFactory.MakeDeck(_dType));
}
