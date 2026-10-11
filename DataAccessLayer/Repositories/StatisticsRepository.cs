using DataAccessLayer.Context;
using DataAccessLayer.DTOs;
using DataAccessLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories
{
    public class StatisticsRepository : IStatisticsRepository
    {
        private readonly BankDbContext _dbContext;

        public StatisticsRepository(BankDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<CountryStatsDTO>> GetCountryStatsAsync()
        {
            var customers = await _dbContext.Customers
        .AsNoTracking()
        .GroupBy(c => c.Country)
        .Select(g => new { Country = g.Key, Count = g.Count() })
        .ToListAsync();

            var accounts = await _dbContext.Dispositions
                .AsNoTracking()
                .Where(d => d.Type == "OWNER")
                .GroupBy(d => d.Customer.Country)
                .Select(g => new
                {
                    Country = g.Key,
                    Count = g.Count(),
                    Balance = g.Sum(d => d.Account.Balance)
                })
                .ToListAsync();

            return customers
                .OrderBy(c => c.Country)
                .Select(c =>
                {
                    var a = accounts.FirstOrDefault(x => x.Country == c.Country);
                    return new CountryStatsDTO
                    {
                        Country = c.Country,
                        CustomerCount = c.Count,
                        AccountCount = a?.Count ?? 0,
                        TotalBalance = a?.Balance ?? 0m
                    };
                })
                .ToList();
        }


        public async Task<List<TopCustomerDTO>> GetTopCustomersByCountryAsync(string country)
        {
            return await _dbContext.Customers
                .AsNoTracking()
                .Where(c => c.Country == country)
                .Select(c => new TopCustomerDTO
                {
                    CustomerId = c.CustomerId,
                    Name = c.Givenname + " " + c.Surname,
                    TotalBalance = c.Dispositions
                        .Where(d => d.Type == "OWNER")
                        .Select(d => d.Account)
                        .Distinct()
                        .Sum(a => (decimal?)a.Balance) ?? 0m
                })
                .OrderByDescending(c => c.TotalBalance)
                .ThenBy(c => c.CustomerId)
                .Take(10)
                .ToListAsync();
        }
    }
}
