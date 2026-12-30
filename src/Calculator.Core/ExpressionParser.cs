namespace Calculator.Core;

public sealed class ExpressionParser
{
    public const int MaxLength = 1024;

    private static int Priority(char op) => op switch
    {
        '~' => 3, // Prefix minus
        '*' or '/' => 2,
        '+' or '-' => 1,
        _ => 0,
    };

    public string ToPostfix(string infix)
    {
        if (string.IsNullOrWhiteSpace(infix) || infix.Length > MaxLength)
            throw new FormatException();

        var text = ExpressionNormalizer.Normalize(infix);
        var output = new List<string>();
        var operators = new Stack<char>();
        var operand = true;
        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (char.IsWhiteSpace(c)) continue;
            if (char.IsAsciiDigit(c) || c == '.')
            {
                if (!operand) throw new FormatException();
                var start = i;
                var dots = 0;
                while (i < text.Length && (char.IsAsciiDigit(text[i]) || text[i] == '.'))
                {
                    if (text[i++] == '.' && ++dots > 1) throw new FormatException();
                }
                if (i - start == dots) throw new FormatException();
                output.Add(text[start..i]);
                i--;
                operand = false;
            }
            else if (operand && c is '(' or '-')
            {
                operators.Push(c == '-' ? '~' : c);
            }
            else if (operand) throw new FormatException();
            else if (c == ')')
            {
                while (operators.Count > 0 && operators.Peek() != '(')
                    output.Add(operators.Pop().ToString());
                if (!operators.TryPop(out _)) throw new FormatException();
            }
            else if (c == '%') output.Add("%");
            else if (c is '+' or '-' or '*' or '/')
            {
                while (operators.TryPeek(out var top) && Priority(top) >= Priority(c))
                    output.Add(operators.Pop().ToString());
                operators.Push(c);
                operand = true;
            }
            else throw new FormatException();
        }

        if (operand || operators.Contains('(')) throw new FormatException();
        foreach (var op in operators) output.Add(op.ToString());
        return string.Join(' ', output);
    }
}
