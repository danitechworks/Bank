namespace Web.ViewModels.Accounts
{
    public class WithdrawalConfirmationViewModel
    {
        public int AccountId { get; set; }
        public List<string> CustomerNames { get; set; } = new();
        public int TransactionId { get; set; }
        public DateOnly Date { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Operation { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal Balance { get; set; }
    }
}
