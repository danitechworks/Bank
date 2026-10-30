using DataAccessLayer.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Services.Implementations;
using Services.Interfaces;

namespace Services.DependencyInjection
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddBankServices(this IServiceCollection services, string connectionString)
        {
            services.AddDataAccess(connectionString);

            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IStatisticsService, StatisticsService>();
            services.AddScoped<IApplicationInitializer, ApplicationInitializer>();

            return services;
        }
    }
}
