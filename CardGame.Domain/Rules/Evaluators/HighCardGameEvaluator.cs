using CardGame.Domain.Model.Players;

namespace CardGame.Domain.Rules.Evaluators;

public class HighCardGameEvaluator : IGameEvaluator
{
    public Player EvaluateWinner(IReadOnlyList<Player> players)
    {
        ArgumentNullException.ThrowIfNull(players);
        if (players.Count == 0)
            throw new ArgumentException("Players list must not be empty.", nameof(players));
        var bestPlayer = players[0];
        var bestCard = bestPlayer.GetHandCard(0);
        var bestRank = bestCard.Rank;
        var bestSuit = bestCard.Suit;

        foreach (Player p in players)
        {
            var card = p.GetHandCard(0);
            if (card.Rank > bestRank || (card.Rank == bestRank && card.Suit > bestSuit))
            {
                bestPlayer = p;
                bestRank = card.Rank;
                bestSuit = card.Suit;
            }
        }
        return bestPlayer;
    }
}
