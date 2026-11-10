using DataAccessLayer.Models;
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

        public async Task<List<CustomerSearchResultDTO>> SearchCustomersAsync(string? name = null, string? city = null, int page = 1)
        {
            const int pageSize = 50;
            page = Math.Max(1, page);

            var query = _context.Customers.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(name))
            {
                name = name.Trim();
                query = query.Where(c =>
                    c.Givenname.Contains(name) ||
                    c.Surname.Contains(name) ||
                    (c.Givenname + " " + c.Surname).Contains(name));
            }

            if (!string.IsNullOrWhiteSpace(city))
            {
                city = city.Trim();

                query = query.Where(c => c.City.Contains(city));
            }
                        

            return await query
               .OrderBy(c => c.CustomerId)
               .Skip((page - 1) * pageSize)
               .Take(pageSize + 1)
               .Select(c => new CustomerSearchResultDTO
               {
                   CustomerId = c.CustomerId,
                   GivenName = c.Givenname,
                   Surname = c.Surname,
                   StreetAddress = c.Streetaddress,
                   City = c.City,
                   Zipcode = c.Zipcode,
                   Country = c.Country,
                   CountryCode = c.CountryCode,
                   NationalId = c.NationalId
               })
               .ToListAsync();
        }

        public async Task<int> CreateAsync(CustomerInputDTO customer, CancellationToken cancellationToken = default)
        {
            var newCustomer = new Customer();
            ApplyCustomerInput(newCustomer, customer);

            newCustomer.Dispositions.Add(new Disposition
            {
                Type = "OWNER",
                Customer = newCustomer,
                Account = new Account
                {
                    Frequency = "Monthly",
                    Created = DateOnly.FromDateTime(DateTime.Today),
                    Balance = 0m
                }
            });

            _context.Customers.Add(newCustomer);
            await _context.SaveChangesAsync(cancellationToken);

            return newCustomer.CustomerId;
        }

        public async Task<bool> UpdateAsync(int customerId, CustomerInputDTO customer, CancellationToken cancellationToken = default)
        {
            var existingCustomer = await _context.Customers
                .SingleOrDefaultAsync(c => c.CustomerId == customerId, cancellationToken);

            if (existingCustomer is null)
            {
                return false;
            }

            ApplyCustomerInput(existingCustomer, customer);
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }

        private static void ApplyCustomerInput(Customer target, CustomerInputDTO input)
        {
            target.Gender = input.Gender.Trim();
            target.Givenname = input.GivenName.Trim();
            target.Surname = input.Surname.Trim();
            target.Streetaddress = input.StreetAddress.Trim();
            target.City = input.City.Trim();
            target.Zipcode = input.Zipcode.Trim();
            target.Country = input.Country.Trim();
            target.CountryCode = input.CountryCode.Trim().ToUpperInvariant();
            target.Birthday = input.Birthday;
            target.NationalId = input.NationalId?.Trim();
            target.Telephonecountrycode = input.TelephoneCountryCode?.Trim();
            target.Telephonenumber = input.TelephoneNumber?.Trim();
            target.Emailaddress = input.EmailAddress?.Trim();
        }
    }
}
