using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Services.DependencyInjection;
using Services.Implementations;

namespace SuspiciousActivity.Scanner;

internal class Program
{    
    static async Task Main(string[] args) 
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] =
                    Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            })
            .Build();

        var services = new ServiceCollection();
        services.AddBankServices(configuration);

        using var serviceProvider = services.BuildServiceProvider();

        Console.WriteLine("Bank services registered.");

        using var scope = serviceProvider.CreateScope();

        var scanner = scope.ServiceProvider.GetRequiredService<SuspiciousActivityService>();

        var flaggedRows = 0;

        await foreach (var row in scanner.FindSuspiciousTransactionsAsync())
        {
            flaggedRows++;
        }

        Console.WriteLine($"Scan complete. Flagged {flaggedRows:N0} customer transaction rows.");
    }
}