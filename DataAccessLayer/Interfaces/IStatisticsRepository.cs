using DataAccessLayer.DTOs;

namespace DataAccessLayer.Interfaces
{
    public interface IStatisticsRepository
    {
        Task<List<CountryStatsDTO>> GetCountryStatsAsync();
        Task<List<TopCustomerDTO>> GetTopCustomersByCountryAsync(string country);
    }
}
