using Calculator.Core;

namespace Calculator.Core.Tests;

public class RegressionTests
{
    private readonly ExpressionCalculator _calculator = new();

    [Theory]
    [InlineData("1/0.5", "2")]
    [InlineData("0,1+0.2", "0.3")]
    [InlineData("2400 × 15%", "360")]
    [InlineData("-(2+3)*-4", "20")]
    [InlineData("3*-(-.5)", "1.5")]
    [InlineData("12 ÷ 3 ÷ 2", "2")]
    [InlineData("1/(0+2)", "0.5")]
    [InlineData("−4−−2", "-2")]
    [InlineData("10000000000000000+1", "10000000000000001")]
    public void PreciseResults(string expression, string text) =>
        Assert.Equal(text, _calculator.Calculate(expression).Text);

    [Theory]
    [InlineData("1 / (3 - 3)")]
    [InlineData("1 / -0")]
    [InlineData("1 / 0%")]
    public void ComputedZero(string expression) =>
        Assert.Equal(ErrorMessages.DivisionByZero, _calculator.Calculate(expression).ErrorMessage);

    [Theory]
    [InlineData(null)]
    [InlineData("1..2")]
    [InlineData("1 2")]
    [InlineData("1 .2")]
    [InlineData("2(3)")]
    [InlineData("()")]
    [InlineData(".")]
    [InlineData("(3)(4)")]
    [InlineData(")(1")]
    [InlineData("5=4")]
    [InlineData("2+*2")]
    [InlineData("10000000000000000000000000000000")]
    public void RejectsInvalidInput(string? text) => Assert.False(_calculator.Calculate(text).IsSuccess);

    [Fact]
    public void RejectsOversizedInput() => Assert.False(_calculator.Calculate(new string('2', 1025)).IsSuccess);
}
