using System.Text.RegularExpressions;

namespace Calculator.Core;

public sealed class ExpressionValidator
{
    private static readonly Regex InvalidCharactersRegex = new(
        "[!|@|#|$|%|^|&|№|;|:|?|,|<|>|'|`|~|}|{|_]",
        RegexOptions.Compiled);

    private static readonly Regex LettersRegex = new("[a-zA-Zа-яА-ЯёЁ]", RegexOptions.Compiled);
    private static readonly Regex HasDigitRegex = new("[0-9]", RegexOptions.Compiled);
    private static readonly Regex DivisionByZeroRegex = new(
        @"/\s*\(?\s*0+(?:\.0+)?\s*\)?(?!\d)",
        RegexOptions.Compiled);

    public ValidationResult TryValidate(string? expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            return ValidationResult.Failure(ErrorMessages.InvalidExpression);
        }

        var expr = expression.Trim();

        if (InvalidCharactersRegex.IsMatch(expr))
        {
            return ValidationResult.Failure(ErrorMessages.InvalidExpression);
        }

        if (expr.Contains('"'))
        {
            return ValidationResult.Failure(ErrorMessages.InvalidExpression);
        }

        if (expr[0] is '/' or '*' or '+' or ')')
        {
            return ValidationResult.Failure(ErrorMessages.InvalidExpression);
        }

        var lastIndex = expr.Length - 1;
        if (expr[lastIndex] is '*' or '/' or '+' or '-')
        {
            return ValidationResult.Failure(ErrorMessages.InvalidExpression);
        }

        if (LettersRegex.IsMatch(expr) || !HasDigitRegex.IsMatch(expr))
        {
            return ValidationResult.Failure(ErrorMessages.InvalidExpression);
        }

        if (DivisionByZeroRegex.IsMatch(expr))
        {
            return ValidationResult.Failure(ErrorMessages.DivisionByZero);
        }

        var openBrackets = 0;
        var closeBrackets = 0;

        for (var i = 0; i < expr.Length; i++)
        {
            if (expr[i] == '(')
            {
                openBrackets++;
            }

            if (expr[i] == ')')
            {
                closeBrackets++;
            }

            if (i < lastIndex
                && expr[i] is '*' or '/' or '+' or '-'
                && expr[i + 1] is '*' or '/' or '+' or '-')
            {
                return ValidationResult.Failure(ErrorMessages.InvalidExpression);
            }

            if (expr[i] == '(' && i < lastIndex && expr[i + 1] is '/' or '+' or '*')
            {
                return ValidationResult.Failure(ErrorMessages.InvalidExpression);
            }

            if (expr[i] == ')' && i > 0 && expr[i - 1] is '/' or '+' or '*' or '-')
            {
                return ValidationResult.Failure(ErrorMessages.InvalidExpression);
            }

            if (expr[i] == '(' && i > 0 && expr[i - 1] != '(' && expr[i - 1] is not ('/' or '+' or '*' or '-'))
            {
                return ValidationResult.Failure(ErrorMessages.InvalidExpression);
            }

            if (expr[i] == ')' && i < lastIndex && expr[i + 1] != ')' && expr[i + 1] is not ('/' or '+' or '*' or '-'))
            {
                return ValidationResult.Failure(ErrorMessages.InvalidExpression);
            }
        }

        if (openBrackets != closeBrackets)
        {
            return ValidationResult.Failure(ErrorMessages.InvalidExpression);
        }

        return ValidationResult.Success();
    }
}
