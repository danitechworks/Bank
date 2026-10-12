namespace Web.ViewModels.Customers
{
    public class CustomerSearchResultViewModel
    {
        public int CustomerId { get; set; }
        public string GivenName { get; set; } = "";
        public string Surname { get; set; } = "";
        public string StreetAddress { get; set; } = "";
        public string City { get; set; } = "";
        public string Zipcode { get; set; } = "";
        public string Country { get; set; } = "";
        public string CountryCode { get; set; } = "";
        public string? NationalId { get; set; }
    }
}
