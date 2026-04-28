namespace Calculator.Core;

public sealed class ExpressionCalculator
{
    private readonly ExpressionValidator _validator = new();
    private readonly ExpressionParser _parser = new();
    private readonly ExpressionEvaluator _evaluator = new();

    public CalculationResult Calculate(string expression)
    {
        var validation = _validator.TryValidate(expression);
        if (!validation.IsValid)
        {
            return CalculationResult.Failure(validation.ErrorMessage!);
        }

        try
        {
            var normalized = ExpressionNormalizer.Normalize(expression.Trim());
            var postfix = _parser.ToPostfix(normalized);
            var value = _evaluator.Evaluate(postfix);
            return CalculationResult.Success(value);
        }
        catch (DivideByZeroException)
        {
            return CalculationResult.Failure(ErrorMessages.DivisionByZero);
        }
    }
}
