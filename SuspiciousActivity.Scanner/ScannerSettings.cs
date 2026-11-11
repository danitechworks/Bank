using Microsoft.Extensions.Configuration;
using System.Text.Json.Nodes;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace SuspiciousActivity.Scanner;

internal record ScannerSettings(IConfiguration BankConfiguration, string ReportsFolder,
    string CheckpointPath, string LegacyCheckpointPath)
{
    public static ScannerSettings Load()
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

        var configuredReportsPath = Environment.GetEnvironmentVariable("SuspiciousActivity__ReportsPath");
        var reportsFolder = string.IsNullOrWhiteSpace(configuredReportsPath)
            ? Path.Combine(scannerProjectFolder, "Reports")
            : Path.GetFullPath(configuredReportsPath);

        var database = new SqlConnectionStringBuilder(connectionString);
        var databaseKey = $"{database.DataSource}\n{database.InitialCatalog}".ToUpperInvariant();
        var databaseHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(databaseKey)));
        var checkpointPath = Path.Combine(reportsFolder, $"checkpoint-{databaseHash[..12]}.txt");
        var legacyCheckpointPath = Path.Combine(reportsFolder, $"checkpoint-{databaseHash}.txt");

        return new ScannerSettings(configuration, reportsFolder, checkpointPath, legacyCheckpointPath);
    }
}
