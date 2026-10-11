using DataAccessLayer.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Interfaces
{
    public interface IStatisticsRepository
    {
        Task<List<CountryStatsDTO>> GetCountryStatsAsync();

        Task<List<TopCustomerDTO>> GetTopCustomersByCountryAsync(string country);
    }
}
