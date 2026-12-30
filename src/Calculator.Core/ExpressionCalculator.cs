using System.Globalization;

namespace Calculator.Core;

public sealed class ExpressionCalculator
{
    private readonly ExpressionParser _parser = new();
    private readonly ExpressionEvaluator _evaluator = new();

    public CalculationResult Calculate(string? expression)
    {
        if (expression is { Length: > ExpressionParser.MaxLength })
            return CalculationResult.Failure("Выражение длиннее 1024 символов");
        try
        {
            var postfix = _parser.ToPostfix(expression ?? "");
            var value = _evaluator.EvaluateDecimal(postfix);
            return CalculationResult.Success((double)value) with
            {
                Text = value.ToString("0.############################", CultureInfo.InvariantCulture),
                Postfix = postfix,
            };
        }
        catch (DivideByZeroException) { return CalculationResult.Failure(ErrorMessages.DivisionByZero); }
        catch (OverflowException) { return CalculationResult.Failure("Число вне диапазона decimal"); }
        catch (FormatException) { return CalculationResult.Failure(ErrorMessages.InvalidExpression); }
    }
}
