using System;
using System.Collections.Generic;
using System.Text;
using DataAccessLayer.DTOs;

namespace DataAccessLayer.Interfaces
{
    public interface ICustomerRepository
    {
        Task<CustomerDetailsDTO?> GetCustomerByIdAsync(int id);
    }
}
