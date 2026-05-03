using Calculator.Core;

var calculator = new ExpressionCalculator();

Console.WriteLine("Calculator — введите выражение (+, -, *, /, скобки). Команды: exit, quit");
Console.WriteLine();

while (true)
{
    Console.Write("Введите выражение: ");
    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
    {
        continue;
    }

    if (input.Trim().Equals("exit", StringComparison.OrdinalIgnoreCase)
        || input.Trim().Equals("quit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    var result = calculator.Calculate(input);
    if (result.IsSuccess)
    {
        Console.WriteLine(result.Value);
    }
    else
    {
        Console.WriteLine(result.ErrorMessage);
    }
}
