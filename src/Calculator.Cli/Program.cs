using System.Text;
using System.Text.Json;
using Calculator.Core;

Console.OutputEncoding = new UTF8Encoding(false);
var calculator = new ExpressionCalculator();
var json = args.Contains("--json");
var explain = args.Contains("--postfix");
var interactive = !Console.IsInputRedirected && !Console.IsOutputRedirected && !json;
var color = interactive && Environment.GetEnvironmentVariable("NO_COLOR") is null;
string Ink(string text, int code) => color ? $"\x1b[{code}m{text}\x1b[0m" : text;
var history = new Queue<string>();

void Help() => Console.WriteLine("""
    Calculator 1.1.0   •   calc-cli [--json] [--postfix] ["выражение"]
    +  -  *  /  ( )  %     15% = 0.15     2,5 = 2.5
    history  ·  clear  ·  help  ·  exit
    """);

bool Run(string expression)
{
    var result = calculator.Calculate(expression);
    if (json)
    {
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            expression,
            ok = result.IsSuccess,
            result = result.Text,
            error = result.ErrorMessage,
            postfix = explain ? result.Postfix : null,
        }));
    }
    else if (!result.IsSuccess) Console.Error.WriteLine(Ink(result.ErrorMessage!, 91));
    else
    {
        if (explain) Console.WriteLine(Ink($"RPN  {result.Postfix}", 90));
        Console.WriteLine(interactive && args.Length == 0 ? Ink($"  =  {result.Text}", 96) : result.Text);
    }

    if (interactive && result.IsSuccess)
    {
        if (history.Count == 50) history.Dequeue();
        history.Enqueue($"{expression} = {result.Text}");
    }
    return result.IsSuccess;
}

if (args.Any(a => a is "-h" or "--help")) { Help(); return 0; }
if (args.Contains("--version")) { Console.WriteLine("1.1.0"); return 0; }
var parts = args.Where(a => a is not ("--json" or "--postfix")).ToArray();
if (parts.Length > 0) return Run(string.Join(' ', parts)) ? 0 : 1;

if (interactive)
{
    Console.WriteLine(Ink("  ◩  Calculator   /   1.1.0", 96));
    Console.WriteLine(Ink("  +  −  ×  ÷  ( )  %     help   history   exit\n", 90));
}
var failed = false;
while (true)
{
    if (interactive) Console.Write(Ink("  ›  ", 93));
    var line = Console.ReadLine()?.Trim();
    if (line is null) break;
    if (line.Length == 0) continue;
    if (interactive)
    {
        switch (line.ToLowerInvariant())
        {
            case "exit": case "quit": return 0;
            case "help": Help(); continue;
            case "history":
                Console.WriteLine(history.Count == 0 ? "История пуста" : string.Join(Environment.NewLine, history));
                continue;
            case "clear": history.Clear(); Console.Clear(); continue;
        }
    }
    if (!Run(line)) failed = true;
}
return !interactive && failed ? 1 : 0;
