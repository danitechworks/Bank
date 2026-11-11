using Microsoft.Extensions.DependencyInjection;
using Services.DependencyInjection;
using Services.Implementations;

namespace SuspiciousActivity.Scanner;

internal static class Program
{
    private static async Task Main()
    {
        var settings = ScannerSettings.Load();

        var services = new ServiceCollection();
        services.AddBankServices(settings.BankConfiguration);
        using var serviceProvider = services.BuildServiceProvider();

        Console.WriteLine("Bank services registered.");
        Console.WriteLine("Suspicious activity scanner initialized, scan in process.");

        using var scope = serviceProvider.CreateScope();
        var scanner = scope.ServiceProvider.GetRequiredService<SuspiciousActivityService>();
        var checkpointPath = settings.CheckpointPath;
        var lastProcessedId = await ScanCheckpoint.ReadAsync(checkpointPath, settings.LegacyCheckpointPath);
        var latestTransactionId = await scanner.GetLatestTransactionIdAsync();

        var flaggedRows = await CountryReportWriter.WriteAsync(
            scanner.FindSuspiciousTransactionsAsync(lastProcessedId, latestTransactionId),
            settings.ReportsFolder);
        await ScanCheckpoint.SaveAsync(checkpointPath, latestTransactionId);

        Console.WriteLine($"Scan complete. Wrote {flaggedRows:N0} customer transaction rows.");
        Console.WriteLine($"Reports saved to {settings.ReportsFolder}");
    }
}
