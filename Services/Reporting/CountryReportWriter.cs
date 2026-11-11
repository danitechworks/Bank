using DataAccessLayer.DTOs;
using Services.Validation;
using System.Globalization;

namespace Services.Reporting;

public static class CountryReportWriter
{
    public static async Task<ScanReportResult> WriteAsync(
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
        var transactionIds = new HashSet<int>();
        var reportFiles = new Dictionary<string, string>();

        try
        {
            foreach (var country in CustomerCountries.Codes)
            {
                var fileName = $"{scanTimestamp}_{country.Value}.txt";
                var reportPath = Path.Combine(reportsFolder, fileName);
                reportFiles.Add(country.Key, fileName);
                var reportStream = new FileStream(reportPath, FileMode.CreateNew, FileAccess.Write);
                writers.Add(country.Key, new StreamWriter(reportStream));
            }

            await foreach (var row in suspiciousRows)
            {
                await writers[row.Country].WriteLineAsync(
                    $"{row.CustomerName} | Account {row.AccountId} | " +
                    $"Transaction {row.TransactionId} | {row.Date:yyyy-MM-dd} | {row.Amount:N2} SEK");

                flaggedRows++;
                transactionIds.Add(row.TransactionId);
            }
        }
        finally
        {
            foreach (var writer in writers.Values)
            {
                await writer.DisposeAsync();
            }
        }

        return new ScanReportResult(transactionIds.Count, flaggedRows, reportFiles);
    }
}
