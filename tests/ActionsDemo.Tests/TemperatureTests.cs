using ActionsDemo.Api;

namespace ActionsDemo.Tests;

public class TemperatureTests
{
    [Theory]
    [InlineData(0, 32)]
    [InlineData(100, 212)]
    [InlineData(100, 999)]
    [InlineData(-40, -40)]
    public void Converts_celsius_to_fahrenheit(double celsius, double expected)
    {
        Assert.Equal(expected, Temperature.ToFahrenheit(celsius), precision: 5);
    }

    [Theory]
    [InlineData(-300)]
    [InlineData(double.NaN)]
    public void Rejects_impossible_temperature(double celsius)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Temperature.ToFahrenheit(celsius));
    }
}
