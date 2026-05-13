using Calculator.Core;

namespace Calculator.Core.Tests;

public class ExpressionCalculatorTests
{
    private readonly ExpressionCalculator _calculator = new();

    [Theory]
    [InlineData("2+3", 5)]
    [InlineData("2+3*4", 14)]
    [InlineData("(2+3)*4", 20)]
    [InlineData("-5+3", -2)]
    [InlineData("( -2 + 1 )", -1)]
    [InlineData("10/2", 5)]
    [InlineData("3.5+1.5", 5)]
    public void Calculate_ReturnsExpectedResult(string expression, double expected)
    {
        var result = _calculator.Calculate(expression);

        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("5/0")]
    [InlineData("2++3")]
    public void Calculate_ReturnsFailureForInvalidInput(string expression)
    {
        var result = _calculator.Calculate(expression);

        Assert.False(result.IsSuccess);
        Assert.NotNull(result.ErrorMessage);
    }
}
