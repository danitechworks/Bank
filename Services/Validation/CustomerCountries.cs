using System.Collections.ObjectModel;

namespace Services.Validation;

public static class CustomerCountries
{
    public static IReadOnlyDictionary<string, string> Codes { get; } =
        new ReadOnlyDictionary<string, string>(
            new Dictionary<string, string>
            {
                ["Denmark"] = "DK",
                ["Finland"] = "FI",
                ["Norway"] = "NO",
                ["Sweden"] = "SE"
            });

    public static string PostalCodePattern(string countryCode) => countryCode switch
    {
        "DK" or "NO" => @"^[0-9]{4}$",
        "FI" => @"^[0-9]{5}$",
        "SE" => @"^[0-9]{3} ?[0-9]{2}$",
        _ => throw new ArgumentOutOfRangeException(nameof(countryCode))
    };
}
