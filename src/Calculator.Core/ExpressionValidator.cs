namespace Calculator.Core;

public sealed class ExpressionValidator
{
    private readonly ExpressionCalculator _calculator = new();

    public ValidationResult TryValidate(string? expression)
    {
        var result = _calculator.Calculate(expression);
        return result.IsSuccess ? ValidationResult.Success() : ValidationResult.Failure(result.ErrorMessage!);
    }
}
