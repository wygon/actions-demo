using ActionsDemo.Api;

var app = WebApplication.CreateBuilder(args).Build();

app.MapGet("/health", () => "OK");

app.MapGet("/fahrenheit/{celsius:double}", (double celsius) =>
{
    try
    {
        return Results.Ok(new { celsius, fahrenheit = Temperature.ToFahrenheit(celsius) });
    }
    catch (ArgumentOutOfRangeException)
    {
        return Results.BadRequest(new { error = $"Minimum: {Temperature.AbsoluteZeroCelsius}" });
    }
});

app.Run();
