using CardGame.Domain.Model.Players;

namespace CardGame.Domain.Rules.Evaluators;

public class LowCardGameEvaluator : IGameEvaluator
{
    public Player EvaluateWinner(IReadOnlyList<Player> players)
    {
        ArgumentNullException.ThrowIfNull(players);
        if (players.Count == 0)
            throw new ArgumentException("Player list must not be empty", nameof(players));
        var lowestPlayer = players[0];
        var lowestCard = lowestPlayer.GetHandCard(0);
        var lowestRank = lowestCard.Rank;
        var lowestSuit = lowestCard.Suit;

        foreach (Player p in players)
        {
            var card = p.GetHandCard(0);
            if (card.Rank < lowestRank || (card.Rank == lowestRank && card.Suit < lowestSuit))
            {
                lowestPlayer = p;
                lowestRank = card.Rank;
                lowestSuit = card.Suit;
            }
        }
        return lowestPlayer;
    }
}
