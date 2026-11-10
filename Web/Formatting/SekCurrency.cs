using System.Globalization;

namespace Web.Formatting;

public static class SekCurrency
{
    private static readonly CultureInfo SwedishCulture = CultureInfo.GetCultureInfo("sv-SE");

    public static string Format(decimal amount)
    {
        return amount.ToString("N2", SwedishCulture) + "\u00A0SEK";
    }
}
