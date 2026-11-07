using System.ComponentModel.DataAnnotations;
using Web.Validation;

namespace Web.ViewModels.Customers;

public class CreateCustomerViewModel
{
    [Required]
    [StringLength(6)]
    public string Gender { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Display(Name = "First name")]
    public string GivenName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Display(Name = "Last name")]
    public string Surname { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Display(Name = "Street address")]
    public string StreetAddress { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required]
    [StringLength(15)]
    [Display(Name = "Postal code")]
    public string Zipcode { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Country { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[A-Za-z]{2}$",
        ErrorMessage = "Enter a two-letter country code.")]
    [Display(Name = "Country code")]
    public string CountryCode { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Date of birth")]
    public DateOnly? Birthday { get; set; }

    [StringLength(20)]
    [Display(Name = "National ID")]
    public string? NationalId { get; set; }

    [StringLength(10)]
    [Display(Name = "Telephone country code")]
    public string? TelephoneCountryCode { get; set; }

    [StringLength(25)]
    [Display(Name = "Telephone number")]
    public string? TelephoneNumber { get; set; }

    [StringLength(100)]
    [EmailAddress]
    [RegularExpression(StaffEmailValidation.Pattern,
        ErrorMessage = StaffEmailValidation.ErrorMessage)]
    [Display(Name = "Email")]
    public string? EmailAddress { get; set; }
}