using Microsoft.Extensions.DependencyInjection;
using Services.DependencyInjection;
using Services.Reporting;
using Microsoft.Extensions.Configuration;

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
        var runner = scope.ServiceProvider.GetRequiredService<SuspiciousActivityScanRunner>();
        var connectionString = settings.BankConfiguration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        var flaggedRows = await runner.RunAsync(settings.ReportsFolder, connectionString);
        
        Console.WriteLine($"Scan complete. Wrote {flaggedRows:N0} customer transaction rows.");
        Console.WriteLine($"Reports saved to {settings.ReportsFolder}");
    }
}
