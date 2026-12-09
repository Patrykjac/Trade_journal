using System.Reflection;

namespace TradeJournal.Web;

public static class AppInfo
{
    public static string Version { get; } = ReadVersion();

    private static string ReadVersion()
    {
        var informational = typeof(AppInfo).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

        // Wersja informacyjna może mieć dopisek po plusie (skrót commita), więc go obcinamy.
        return informational?.Split('+')[0] ?? "dev";
    }
}