using Microsoft.Data.SqlClient;
using Services.Implementations;
using System.Security.Cryptography;
using System.Text;

namespace Services.Reporting;

public class SuspiciousActivityScanRunner
{
    private readonly SuspiciousActivityService _scanner;

    public SuspiciousActivityScanRunner(SuspiciousActivityService scanner)
    {
        _scanner = scanner;
    }

    public async Task<ScanReportResult> RunAsync(string reportsFolder, string connectionString)
    {
        var database = new SqlConnectionStringBuilder(connectionString);
        var databaseKey = $"{database.DataSource}\n{database.InitialCatalog}".ToUpperInvariant();
        var databaseHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(databaseKey)));

        var checkpointPath = Path.Combine(reportsFolder, $"checkpoint-{databaseHash[..12]}.txt");
        var legacyCheckpointPath = Path.Combine(reportsFolder, $"checkpoint-{databaseHash}.txt");

        var lastProcessedId = await ScanCheckpoint.ReadAsync(checkpointPath, legacyCheckpointPath);
        var latestTransactionId = await _scanner.GetLatestTransactionIdAsync();

        var results = await CountryReportWriter.WriteAsync(
            _scanner.FindSuspiciousTransactionsAsync(lastProcessedId, latestTransactionId),
            reportsFolder);

        await ScanCheckpoint.SaveAsync(checkpointPath, latestTransactionId);

        return results;
    }
}
