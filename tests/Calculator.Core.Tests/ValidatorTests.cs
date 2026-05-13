using Calculator.Core;

namespace Calculator.Core.Tests;

public class ValidatorTests
{
    private readonly ExpressionValidator _validator = new();

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("(2+3")]
    [InlineData("2++3")]
    [InlineData("2@3")]
    [InlineData("abc")]
    [InlineData("*2+3")]
    [InlineData("2+3*")]
    [InlineData("(+2)")]
    public void TryValidate_RejectsInvalidExpressions(string expression)
    {
        var result = _validator.TryValidate(expression);

        Assert.False(result.IsValid);
        Assert.Equal(ErrorMessages.InvalidExpression, result.ErrorMessage);
    }

    [Theory]
    [InlineData("5/0")]
    [InlineData("10/(0)")]
    [InlineData("1/00")]
    public void TryValidate_RejectsDivisionByZero(string expression)
    {
        var result = _validator.TryValidate(expression);

        Assert.False(result.IsValid);
        Assert.Equal(ErrorMessages.DivisionByZero, result.ErrorMessage);
    }

    [Theory]
    [InlineData("2+3")]
    [InlineData("(2+3)*4")]
    [InlineData("-5+3")]
    [InlineData("3.14*2")]
    public void TryValidate_AcceptsValidExpressions(string expression)
    {
        var result = _validator.TryValidate(expression);

        Assert.True(result.IsValid);
        Assert.Null(result.ErrorMessage);
    }
}
