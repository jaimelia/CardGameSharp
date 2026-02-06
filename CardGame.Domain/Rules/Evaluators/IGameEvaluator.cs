using CardGame.Domain.Model.Players;

namespace CardGame.Domain.Rules.Evaluators;

public interface IGameEvaluator
{
    Player EvaluateWinner(IReadOnlyList<Player> players);
}
