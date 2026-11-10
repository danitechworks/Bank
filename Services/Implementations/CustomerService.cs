using DataAccessLayer.DTOs;
using Services.Interfaces;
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

        public Task<int> CreateAsync(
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
    CancellationToken cancellationToken = default)
        {
            var customer = BuildCustomerInput(
                gender, givenName, surname, streetAddress, city, zipcode,
                country, countryCode, birthday, nationalId,
                telephoneCountryCode, telephoneNumber, emailAddress);

            return _customerRepository.CreateAsync(customer, cancellationToken);
        }

        public Task<bool> UpdateAsync(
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
            CancellationToken cancellationToken = default)
        {
            var customer = BuildCustomerInput(
                gender, givenName, surname, streetAddress, city, zipcode,
                country, countryCode, birthday, nationalId,
                telephoneCountryCode, telephoneNumber, emailAddress);

            return _customerRepository.UpdateAsync(customerId, customer, cancellationToken);
        }

        private static CustomerInputDTO BuildCustomerInput(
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
            string? emailAddress)
        {
            return new CustomerInputDTO
            {
                Gender = gender,
                GivenName = givenName,
                Surname = surname,
                StreetAddress = streetAddress,
                City = city,
                Zipcode = zipcode,
                Country = country,
                CountryCode = countryCode,
                Birthday = birthday,
                NationalId = nationalId,
                TelephoneCountryCode = telephoneCountryCode,
                TelephoneNumber = telephoneNumber,
                EmailAddress = emailAddress
            };
        }
    }
}
