using System;
using System.Collections.Generic;
using System.Text;
using DataAccessLayer.DTOs;
using Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Interfaces;

namespace Services.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public Task<CustomerDetailsDTO?> GetCustomerByIdAsync(int id)
        {
            return _customerRepository.GetCustomerByIdAsync(id);
        }

        public Task<List<CustomerSearchResultDTO>> SearchCustomersAsync(
            string? name = null,
            string? city = null,
            int page = 1)
        {
            return _customerRepository.SearchCustomersAsync(name, city, page);
        }
    }
}
