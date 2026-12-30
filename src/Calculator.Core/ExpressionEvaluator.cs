using System.Globalization;

namespace Calculator.Core;

public sealed class ExpressionEvaluator
{
    public double Evaluate(string postfix) => (double)EvaluateDecimal(postfix);

    public decimal EvaluateDecimal(string postfix)
    {
        var stack = new Stack<decimal>();
        foreach (var token in postfix.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (token is "~" or "%")
            {
                if (!stack.TryPop(out var value)) throw new FormatException();
                stack.Push(token == "~" ? -value : value / 100m);
            }
            else if (token is "+" or "-" or "*" or "/")
            {
                if (!stack.TryPop(out var right) || !stack.TryPop(out var left))
                    throw new FormatException();
                stack.Push(token switch
                {
                    "+" => left + right,
                    "-" => left - right,
                    "*" => left * right,
                    _ => left / right,
                });
            }
            else
            {
                stack.Push(decimal.Parse(token, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture));
            }
        }
        return stack.Count == 1 ? stack.Pop() : throw new FormatException();
    }
}
