using DataAccessLayer.DTOs;

namespace Services.Interfaces
{
    public interface IStatisticsService
    {
        Task<List<CountryStatsDTO>> GetCountryStatsAsync();
        Task<List<TopCustomerDTO>> GetTopCustomersByCountryAsync(string country);
    }
}
