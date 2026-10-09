using System;
using System.Collections.Generic;
using System.Text;
using DataAccessLayer.DTOs;
using Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Context;

namespace Services.Implementations
{
    public class StatisticsService : IStatisticsService
    {
        private readonly BankDbContext _dbContext;

        public StatisticsService(BankDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<CountryStatsDTO>> GetCountryStatsAsync()
        {
            var countryStats = await _dbContext.Customers
                .GroupBy(c => c.Country)
                .Select(g => new CountryStatsDTO
                {
                    Country = g.Key,
                    CustomerCount = g.Count()
                })
                .ToListAsync();

            return countryStats;
        }
    }
}
