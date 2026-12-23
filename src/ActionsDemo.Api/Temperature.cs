namespace ActionsDemo.Api;

public static class Temperature
{
    public const double AbsoluteZeroCelsius = -273.15;

    public static double ToFahrenheit(double celsius)
    {
        if (!double.IsFinite(celsius) || celsius < AbsoluteZeroCelsius)
        {
            throw new ArgumentOutOfRangeException(nameof(celsius));
        }

        return celsius * 9 / 5 + 32;
    }
}
