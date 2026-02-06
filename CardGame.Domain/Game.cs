using CardGame.Domain.Model.Decks;
using CardGame.Domain.Rules.Evaluators;

namespace CardGame.Domain;

public class Game(IGameEvaluator evaluator, Deck deck)
{
    public IGameEvaluator Evaluator { get; } = evaluator;
    public Deck Deck { get; } = deck;
}
