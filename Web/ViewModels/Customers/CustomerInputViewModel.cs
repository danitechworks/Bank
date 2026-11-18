using System.ComponentModel.DataAnnotations;
using Web.Validation;

namespace Web.ViewModels.Customers;

public class CustomerInputViewModel
{
    private const string NamePattern = @"^[\p{L}\p{M}]+(?:[ .'’\u002D]+[\p{L}\p{M}]+)*[.]?$";
    public static readonly DateOnly EarliestBirthday = new(1900, 1, 1);
    public const string BirthdayError = "Enter a date of birth between January 1, 1900 and today.";
    public const string PostalCodeError = "Enter a valid postal code for the selected country.";

    [Required]
    [StringLength(6)]
    [RegularExpression("^(?:[Mm]ale|[Ff]emale)$", ErrorMessage = "Select a gender from the list.")]
    public string Gender { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [UnicodePattern(NamePattern, ErrorMessage = "Enter a first name using letters.")]
    [Display(Name = "First name")]
    public string GivenName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [UnicodePattern(NamePattern, ErrorMessage = "Enter a last name using letters.")]
    [Display(Name = "Last name")]
    public string Surname { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [UnicodePattern(@"^[^\r\n]*\p{L}[^\r\n]*$", ErrorMessage = "Enter a street address containing a street name.")]
    [Display(Name = "Street address")]
    public string StreetAddress { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [UnicodePattern(@"^[^\r\n]*\p{L}[^\r\n]*$", ErrorMessage = "Enter a city name containing letters.")]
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
    [RegularExpression(@"^[0-9][0-9A-Za-z]*(?:[ +\-][0-9A-Za-z]+)*$",
        ErrorMessage = "Enter a national ID that starts with a digit. Letters, spaces, hyphens, and plus signs are allowed after it.")]
    [Display(Name = "National ID")]
    public string? NationalId { get; set; }

    [StringLength(10)]
    [RegularExpression(@"^(?:\+|00)?(?:45|46|47|358)$",
        ErrorMessage = "Enter a supported telephone country code such as +45, +46, +47, or +358.")]
    [Display(Name = "Telephone country code")]
    public string? TelephoneCountryCode { get; set; }

    [StringLength(25)]
    [RegularExpression(@"^(?=(?:[^0-9]*[0-9]){4})[0-9() .-]+$",
        ErrorMessage = "Enter a telephone number with at least four digits. Spaces, parentheses, dots, and hyphens are allowed.")]
    [Display(Name = "Telephone number")]
    public string? TelephoneNumber { get; set; }

    [StringLength(100)]
    [EmailAddress]
    [RegularExpression(StaffEmailValidation.Pattern,
        ErrorMessage = StaffEmailValidation.ErrorMessage)]
    [Display(Name = "Email")]
    public string? EmailAddress { get; set; }
}
