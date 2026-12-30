namespace Calculator.Core;

public sealed record CalculationResult(bool IsSuccess, double Value, string? ErrorMessage)
{
    public string? Text { get; init; }
    public string? Postfix { get; init; }

    public static CalculationResult Success(double value) => new(true, value, null);

    public static CalculationResult Failure(string errorMessage) => new(false, 0, errorMessage);
}
