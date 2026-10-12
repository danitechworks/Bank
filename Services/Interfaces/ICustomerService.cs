using System;
using System.Collections.Generic;
using System.Text;
using DataAccessLayer.DTOs;
using DataAccessLayer.Interfaces;
using DataAccessLayer.Repositories;

namespace Services.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerDetailsDTO?> GetCustomerByIdAsync(int id);

        Task<List<CustomerSearchResultDTO>> SearchCustomersAsync(
            string? name = null,
            string? city = null,
            int page = 1);
    }
}
