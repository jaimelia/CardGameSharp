namespace CardGame.Domain.Rules.Evaluators;

public class EvaluatorFactory
{
    public static IGameEvaluator MakeEvaluator(EvaluatorType type) =>
        type switch
        {
            EvaluatorType.High => new HighCardGameEvaluator(),
            EvaluatorType.Low => new LowCardGameEvaluator(),
            _ => throw new ArgumentOutOfRangeException(
                nameof(type),
                type,
                "Unknown evaluator type"
            ),
        };
}
