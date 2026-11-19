using DataAccessLayer.DTOs;
using Services.Interfaces;
using DataAccessLayer.Interfaces;

namespace Services.Implementations
{
    public class StatisticsService : IStatisticsService
    {
        private readonly IStatisticsRepository _statisticsRepository;

        public StatisticsService(IStatisticsRepository statisticsRepository)
        {
            _statisticsRepository = statisticsRepository;
        }
        public async Task<List<CountryStatsDTO>> GetCountryStatsAsync()
        {
            return await _statisticsRepository.GetCountryStatsAsync();
        }
        public async Task<List<TopCustomerDTO>> GetTopCustomersByCountryAsync(string country)
        {
            return await _statisticsRepository.GetTopCustomersByCountryAsync(country);
        }

    }
}
