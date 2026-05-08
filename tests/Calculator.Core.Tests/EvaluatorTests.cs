using Calculator.Core;

namespace Calculator.Core.Tests;

public class EvaluatorTests
{
    private readonly ExpressionEvaluator _evaluator = new();

    [Theory]
    [InlineData("2 3 +", 5)]
    [InlineData("10 2 /", 5)]
    [InlineData("2 3 4 * +", 14)]
    [InlineData("2 3 + 4 *", 20)]
    [InlineData("3.5 1.5 +", 5)]
    public void Evaluate_ComputesPostfixExpression(string postfix, double expected)
    {
        var result = _evaluator.Evaluate(postfix);

        Assert.Equal(expected, result);
    }
}
