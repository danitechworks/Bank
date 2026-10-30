using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Web.ViewModels.Accounts
{
    public class TransferViewModel
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "Enter a valid sender account number.")]
        [Display(Name = "Sender account")]
        public int SenderAccountId { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Enter a valid receiver account number.")]
        [Display(Name = "Receiver account")]
        public int ReceiverAccountId { get; set; }

        [Required(ErrorMessage = "Enter a transfer amount.")]
        [Range(typeof(decimal), "0.01", "99999999999.99",
            ParseLimitsInInvariantCulture = true,
            ErrorMessage = "The amount must be between 0.01 and 99999999999.99.")]
        [Display(Name = "Transfer amount")]
        public decimal? Amount { get; set; }

        [BindNever]
        public List<string> SenderCustomerNames { get; set; } = new();

        [BindNever]
        public List<string> ReceiverCustomerNames { get; set; } = new();

        [BindNever]
        public decimal SenderBalance { get; set; }

        [BindNever]
        public decimal ReceiverBalance { get; set; }
    }
}
