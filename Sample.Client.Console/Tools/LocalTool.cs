using System.ComponentModel;

namespace Sample.Client.Console.Tools;

public static class LocalTool
{
    [Description("Gets the current time")]
    public static DateTime GetCurrentTime() =>
        DateTime.Now;

    [Description("Gets the weather")]
    public static string GetWeather() =>
        Random.Shared.NextDouble() > 0.5 ? "It's sunny" : "It's raining";
}
