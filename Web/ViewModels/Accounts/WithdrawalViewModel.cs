using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Web.ViewModels.Accounts
{
    public class WithdrawalViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "A valid account number is required.")]
        public int AccountId { get; set; }

        [Required(ErrorMessage = "Enter a withdrawal amount.")]
        [Range(typeof(decimal), "0.01", "99999999999.99",
            ParseLimitsInInvariantCulture = true,
            ErrorMessage = "The withdrawal amount must be between 0.01 and 99999999999.99.")]
        [Display(Name = "Withdrawal amount")]
        public decimal? Amount { get; set; }

        [Required(ErrorMessage = "Select a withdrawal operation.")]
        [Display(Name = "Operation")]
        public string Operation { get; set; } = string.Empty;

        public List<string> CustomerNames { get; set; } = new();

        [BindNever]
        public decimal Balance { get; set; }
    }
}
