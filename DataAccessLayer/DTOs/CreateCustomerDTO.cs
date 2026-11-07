namespace DataAccessLayer.DTOs;

public class CreateCustomerDTO
{
    public string Gender { get; set; } = string.Empty;
    public string GivenName { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string StreetAddress { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Zipcode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;

    public DateOnly? Birthday { get; set; }
    public string? NationalId { get; set; }
    public string? TelephoneCountryCode { get; set; }
    public string? TelephoneNumber { get; set; }
    public string? EmailAddress { get; set; }
}