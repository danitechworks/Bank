using DataAccessLayer.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Interfaces
{
    public interface IStatisticsService
    {
        Task<List<CountryStatsDTO>> GetCountryStatsAsync();

        Task<List<TopCustomerDTO>> GetTopCustomersByCountryAsync(string country);
    }
}
