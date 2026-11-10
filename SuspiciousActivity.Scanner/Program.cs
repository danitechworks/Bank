using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Services.DependencyInjection;
using Services.Interfaces;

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
        var statisticsService = scope.ServiceProvider.GetRequiredService<IStatisticsService>();

        var countries = await statisticsService.GetCountryStatsAsync();
        Console.WriteLine($"Database query succeeded. Found {countries.Count} countries.");
    }
}