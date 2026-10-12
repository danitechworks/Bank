using DataAccessLayer.DTOs;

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
