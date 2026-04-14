namespace Calculator.Core;

public sealed class ExpressionEvaluator
{
    private static bool IsDelimiter(char c) => c is ' ' or '=';

    private static bool IsOperator(char c) => "+-/*".Contains(c);

    private static bool IsNumberChar(char c) => char.IsDigit(c) || c == '.';

    public double Evaluate(string postfix)
    {
        var values = new Stack<double>();

        for (var i = 0; i < postfix.Length; i++)
        {
            var current = postfix[i];

            if (IsDelimiter(current))
            {
                continue;
            }

            if (IsNumberChar(current))
            {
                var number = current.ToString();
                while (i + 1 < postfix.Length && IsNumberChar(postfix[i + 1]))
                {
                    i++;
                    number += postfix[i];
                }

                values.Push(double.Parse(number, System.Globalization.CultureInfo.InvariantCulture));
                continue;
            }

            if (!IsOperator(current))
            {
                continue;
            }

            var right = values.Pop();
            var left = values.Pop();

            var result = current switch
            {
                '+' => left + right,
                '-' => left - right,
                '*' => left * right,
                '/' => left / right,
                _ => throw new InvalidOperationException($"Unsupported operator: {current}"),
            };

            values.Push(result);
        }

        return values.Peek();
    }
}
