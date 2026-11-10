using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Services.DependencyInjection;
using Services.Implementations;
using Services.Validation;
using System.Globalization;
using System.Text.Json.Nodes;

namespace SuspiciousActivity.Scanner;

internal class Program
{    
    static async Task Main(string[] args) 
    {
        var scannerProjectFolder = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            var webSettingsPath = Path.Combine(scannerProjectFolder, "..", "Web", "appsettings.json");
            if (File.Exists(webSettingsPath))
            {
                var webSettings = JsonNode.Parse(File.ReadAllText(webSettingsPath));
                connectionString = webSettings?["ConnectionStrings"]?["DefaultConnection"]?.GetValue<string>();
            }
        }

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Set DefaultConnection in Web/appsettings.json or set ConnectionStrings__DefaultConnection.");
        }

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = connectionString
            })
            .Build();

        var services = new ServiceCollection();
        services.AddBankServices(configuration);

        using var serviceProvider = services.BuildServiceProvider();

        Console.WriteLine("Bank services registered.");

        using var scope = serviceProvider.CreateScope();

        var scanner = scope.ServiceProvider.GetRequiredService<SuspiciousActivityService>();

        var configuredReportsPath = Environment.GetEnvironmentVariable("SuspiciousActivity__ReportsPath");
        var reportsFolder = string.IsNullOrWhiteSpace(configuredReportsPath)
            ? Path.Combine(scannerProjectFolder, "Reports")
            : Path.GetFullPath(configuredReportsPath);
        var scanTimestamp = DateTimeOffset.UtcNow.ToString(
            "yyyy-MM-dd_HH-mm-ss-fff'Z'", CultureInfo.InvariantCulture);

        Directory.CreateDirectory(reportsFolder);

        var writers = new Dictionary<string, StreamWriter>(StringComparer.OrdinalIgnoreCase);
        var flaggedRows = 0;

        try
        {
            foreach (var country in CustomerCountries.Codes)
            {
                var reportPath = Path.Combine(reportsFolder, $"{country.Value}_{scanTimestamp}.txt");
                var reportStream = new FileStream(reportPath, FileMode.CreateNew, FileAccess.Write);
                writers.Add(country.Key, new StreamWriter(reportStream));
            }

            await foreach (var row in scanner.FindSuspiciousTransactionsAsync())
            {
                await writers[row.Country].WriteLineAsync(
                    $"{row.CustomerName} | Account {row.AccountId} | " +
                    $"Transaction {row.TransactionId} | {row.Date:yyyy-MM-dd} | {row.Amount:N2} SEK");

                flaggedRows++;
            }
        }

        // Dispose (Dispose Asynchronous()) the StreamWriter instances to ensure all data is flushed to disk
        finally
        {
            foreach (var writer in writers.Values)
            {
                await writer.DisposeAsync();
            }
        }

        Console.WriteLine($"Scan complete. Wrote {flaggedRows:N0} customer transaction rows.");
        Console.WriteLine($"Reports saved to {reportsFolder}");
    }
}
