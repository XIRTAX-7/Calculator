using System.Text.RegularExpressions;

namespace Calculator.Core;

public static class ExpressionNormalizer
{
    private static readonly Regex DoubleOperatorsRegex = new("(--)|(\\+\\+)", RegexOptions.Compiled);

    public static string Normalize(string expression)
    {
        var normalized = DoubleOperatorsRegex.Replace(expression, "+");
        normalized = Regex.Replace(normalized, @"\s+", string.Empty);

        if (normalized.StartsWith('-'))
        {
            normalized = "0" + normalized;
        }

        normalized = normalized.Replace("(-", "(0-", StringComparison.Ordinal);

        return normalized;
    }
}
