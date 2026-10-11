using DataAccessLayer.DTOs;
using DataAccessLayer.Interfaces;
using DataAccessLayer.Repositories;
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
