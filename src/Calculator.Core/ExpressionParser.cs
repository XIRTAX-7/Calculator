namespace Calculator.Core;

public sealed class ExpressionParser
{
    private static bool IsDelimiter(char c) => c is ' ' or '=';

    private static bool IsOperator(char c) => "+-/*()".Contains(c);

    private static bool IsNumberChar(char c) => char.IsDigit(c) || c == '.';

    private static int GetPriority(char op) => op switch
    {
        '(' => 0,
        ')' => 1,
        '+' or '-' => 2,
        '*' or '/' => 3,
        _ => 4,
    };

    public string ToPostfix(string infix)
    {
        var output = new List<string>();
        var operatorStack = new Stack<char>();

        for (var i = 0; i < infix.Length; i++)
        {
            var current = infix[i];

            if (IsDelimiter(current))
            {
                continue;
            }

            if (IsNumberChar(current))
            {
                var number = current.ToString();
                while (i + 1 < infix.Length && IsNumberChar(infix[i + 1]))
                {
                    i++;
                    number += infix[i];
                }

                output.Add(number);
                continue;
            }

            if (!IsOperator(current))
            {
                continue;
            }

            if (current == '(')
            {
                operatorStack.Push(current);
                continue;
            }

            if (current == ')')
            {
                while (operatorStack.Count > 0 && operatorStack.Peek() != '(')
                {
                    output.Add(operatorStack.Pop().ToString());
                }

                if (operatorStack.Count > 0)
                {
                    operatorStack.Pop();
                }

                continue;
            }

            while (operatorStack.Count > 0
                   && operatorStack.Peek() != '('
                   && GetPriority(current) <= GetPriority(operatorStack.Peek()))
            {
                output.Add(operatorStack.Pop().ToString());
            }

            operatorStack.Push(current);
        }

        while (operatorStack.Count > 0)
        {
            output.Add(operatorStack.Pop().ToString());
        }

        return string.Join(' ', output);
    }
}
