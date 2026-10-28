using DataAccessLayer.DTOs;

namespace Web.ViewModels.Accounts
{
    public class TransferConfirmationViewModel
    {
        public int SenderAccountId { get; set; }
        public int ReceiverAccountId { get; set; }

        public List<string> SenderCustomerNames { get; set; } = new();
        public List<string> ReceiverCustomerNames { get; set; } = new();

        public AccountTransactionViewModel SenderTransaction { get; set; } = new();
        public AccountTransactionViewModel ReceiverTransaction { get; set; } = new();
    }
}
