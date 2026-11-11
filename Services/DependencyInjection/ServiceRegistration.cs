using DataAccessLayer.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Services.Implementations;
using Services.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Services.DependencyInjection
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddBankServices(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration
                .GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' not found.");

            services.AddDataAccess(connectionString);

            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IStatisticsService, StatisticsService>();
            services.AddScoped<IApplicationInitializer, ApplicationInitializer>();
            services.AddScoped<IStaffUserService, StaffUserService>();

            services.AddScoped<SuspiciousActivityService>();

            return services;
        }
    }
}
