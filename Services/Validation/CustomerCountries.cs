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
}