using DataAccessLayer.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Web.ViewModels.Customers
{
    public class CustomerByIdViewModel 
    {
        public int CustomerId { get; set; }
        public string Gender { get; set; } = "";
        public string GivenName { get; set; } = "";
        public string Surname { get; set; } = "";
        public string StreetAddress { get; set; } = "";
        public string City { get; set; } = "";
        public string Zipcode { get; set; } = "";
        public string Country { get; set; } = "";
        public string CountryCode { get; set; } = "";

        public DateOnly? Birthday { get; set; }
        public string? NationalId { get; set; }
        public string? TelephoneCountryCode { get; set; }
        public string? TelephoneNumber { get; set; }
        public string? EmailAddress { get; set; }
        public decimal TotalBalance { get; set; }

        public List<CustomerAccountViewModel> Accounts { get; set; } = new();
    }
}
