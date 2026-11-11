using DataAccessLayer.DTOs;
using Services.Validation;
using System.Globalization;

namespace SuspiciousActivity.Scanner;

internal static class CountryReportWriter
{
    public static async Task<int> WriteAsync(
        IAsyncEnumerable<TransactionScanRow> suspiciousRows,
        string reportsFolder)
    {
        Directory.CreateDirectory(reportsFolder);
        var scanTime = DateTimeOffset.Now;
        var scanTimestamp = scanTime.ToString("yyyy-MM-dd_HH-mm-ss", CultureInfo.InvariantCulture);
        if (Directory.EnumerateFiles(reportsFolder, $"{scanTimestamp}_??.txt").Any())
        {
            scanTimestamp = scanTime.ToString("yyyy-MM-dd_HH-mm-ss.fff", CultureInfo.InvariantCulture);
        }

        var writers = new Dictionary<string, StreamWriter>(StringComparer.OrdinalIgnoreCase);
        var flaggedRows = 0;

        try
        {
            foreach (var country in CustomerCountries.Codes)
            {
                var reportPath = Path.Combine(reportsFolder, $"{scanTimestamp}_{country.Value}.txt");
                var reportStream = new FileStream(reportPath, FileMode.CreateNew, FileAccess.Write);
                writers.Add(country.Key, new StreamWriter(reportStream));
            }

            await foreach (var row in suspiciousRows)
            {
                await writers[row.Country].WriteLineAsync(
                    $"{row.CustomerName} | Account {row.AccountId} | " +
                    $"Transaction {row.TransactionId} | {row.Date:yyyy-MM-dd} | {row.Amount:N2} SEK");

                flaggedRows++;
            }
        }
        finally
        {
            foreach (var writer in writers.Values)
            {
                await writer.DisposeAsync();
            }
        }

        return flaggedRows;
    }
}
