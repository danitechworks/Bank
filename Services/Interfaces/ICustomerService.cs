using DataAccessLayer.DTOs;

namespace Services.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerDetailsDTO?> GetCustomerByIdAsync(int id);
        Task<List<CustomerSearchResultDTO>> SearchCustomersAsync(string? name = null, string? city = null, int page = 1);
        Task<int> CreateAsync(
            string gender,
            string givenName,
            string surname,
            string streetAddress,
            string city,
            string zipcode,
            string country,
            string countryCode,
            DateOnly? birthday,
            string? nationalId,
            string? telephoneCountryCode,
            string? telephoneNumber,
            string? emailAddress,
            CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(
            int customerId,
            string gender,
            string givenName,
            string surname,
            string streetAddress,
            string city,
            string zipcode,
            string country,
            string countryCode,
            DateOnly? birthday,
            string? nationalId,
            string? telephoneCountryCode,
            string? telephoneNumber,
            string? emailAddress,
            CancellationToken cancellationToken = default);
        }
}
