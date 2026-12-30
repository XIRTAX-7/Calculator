using System.Diagnostics;
using System.Net;
using Calculator.Core;

Console.OutputEncoding = new System.Text.UTF8Encoding(false);
var builder = WebApplication.CreateSlimBuilder();
builder.Logging.ClearProviders();
var port = 0;
if (args.Length != 0 && (args.Length != 2 || args[0] != "--port"
    || !int.TryParse(args[1], out port) || port is < 1 or > 65535))
{
    Console.Error.WriteLine("Calculator [--port 1..65535]");
    return 2;
}
builder.WebHost.ConfigureKestrel(k =>
{
    k.Listen(IPAddress.Loopback, port);
    k.Limits.MaxRequestBodySize = 16384;
});
var app = builder.Build();
using var stream = typeof(Program).Assembly.GetManifestResourceStream("index.html")!;
using var reader = new StreamReader(stream);
var page = await reader.ReadToEndAsync();
var calculator = new ExpressionCalculator();
app.Use(async (context, next) =>
{
    if (context.Request.Host.Host != "127.0.0.1")
    {
        context.Response.StatusCode = 400;
        return;
    }
    context.Response.Headers.ContentSecurityPolicy = "default-src 'self'; script-src 'unsafe-inline'; style-src 'unsafe-inline'; img-src data:; frame-ancestors 'none'; base-uri 'none'";
    await next();
});
app.MapGet("/", () => Results.Content(page, "text/html; charset=utf-8"));
app.MapPost("/calculate", (Input input) =>
{
    var result = calculator.Calculate(input.Expression);
    return Results.Ok(new { result.Text, result.ErrorMessage, result.Postfix });
});

await app.StartAsync();
var url = app.Urls.Single();
Console.WriteLine($"Calculator   {url}   •   Ctrl+C — остановить");
if (args.Length == 0)
{
    try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
    catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
    { Console.WriteLine("Откройте адрес в браузере."); }
}
await app.WaitForShutdownAsync();
return 0;

internal record Input(string? Expression);
