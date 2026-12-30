namespace Calculator.Core;

public static class ExpressionNormalizer
{
    public static string Normalize(string expression) => expression.Trim()
        .Replace(',', '.').Replace('×', '*').Replace('÷', '/').Replace('−', '-');
}
