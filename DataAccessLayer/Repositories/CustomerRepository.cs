using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Interfaces;
using DataAccessLayer.DTOs;
using DataAccessLayer.Context;

namespace DataAccessLayer.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly BankDbContext _context;

        public CustomerRepository(BankDbContext context)
        {
            _context = context;
        }


        public async Task<CustomerDetailsDTO?> GetCustomerByIdAsync(int id)
        {
            var customer = await _context.Customers
                .AsNoTracking()
                .Where(c => c.CustomerId == id)
                .Select(c => new CustomerDetailsDTO
                {
                    CustomerId = c.CustomerId,
                    Gender = c.Gender,
                    GivenName = c.Givenname,
                    Surname = c.Surname,
                    StreetAddress = c.Streetaddress,
                    City = c.City,
                    Zipcode = c.Zipcode,
                    Country = c.Country,
                    CountryCode = c.CountryCode,
                    Birthday = c.Birthday,
                    NationalId = c.NationalId,
                    TelephoneCountryCode = c.Telephonecountrycode,
                    TelephoneNumber = c.Telephonenumber,
                    EmailAddress = c.Emailaddress
                })
                .SingleOrDefaultAsync();

            if (customer is null)
                return null;

            customer.Accounts = await _context.Dispositions
                .AsNoTracking()
                .Where(d => d.CustomerId == id)
                .Select(d => new CustomerAccountDTO
                {
                    AccountId = d.AccountId,
                    Balance = d.Account.Balance
                })
                .Distinct()
                .OrderBy(a => a.AccountId)
                .ToListAsync();

            return customer;
        }
    }
}
