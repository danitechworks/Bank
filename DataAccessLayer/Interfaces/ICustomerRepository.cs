using DataAccessLayer.DTOs;

namespace DataAccessLayer.Interfaces
{
    public interface ICustomerRepository
    {
        Task<CustomerDetailsDTO?> GetCustomerByIdAsync(int id);
        Task<List<CustomerSearchResultDTO>> SearchCustomersAsync( string? name = null, string? city = null, int page = 1);
        Task<int> CreateAsync(CustomerInputDTO customer, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(int customerId, CustomerInputDTO customer, CancellationToken cancellationToken = default);
    }
}
