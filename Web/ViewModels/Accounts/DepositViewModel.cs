using System.ComponentModel.DataAnnotations;

namespace Web.ViewModels.Accounts
{
    public class DepositViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "A valid account number is required.")]
        public int AccountId { get; set; }

        [Required(ErrorMessage = "Enter a deposit amount.")]
        [Range(typeof(decimal), "0.01", "9999999999999999.99",
            ErrorMessage = "The deposit amount must be at least 0.01.")]
        [Display(Name = "Deposit amount")]
        public decimal? Amount { get; set; }
    }
}
