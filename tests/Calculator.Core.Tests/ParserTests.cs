using Calculator.Core;

namespace Calculator.Core.Tests;

public class ParserTests
{
    private readonly ExpressionParser _parser = new();

    [Theory]
    [InlineData("2+3*4", "2 3 4 * +")]
    [InlineData("(1+2)*3", "1 2 + 3 *")]
    [InlineData("0-5+3", "0 5 - 3 +")]
    [InlineData("(0-2+1)", "0 2 - 1 +")]
    public void ToPostfix_ConvertsInfixToPostfix(string infix, string expectedPostfix)
    {
        var postfix = _parser.ToPostfix(infix);

        Assert.Equal(expectedPostfix, postfix);
    }
}
