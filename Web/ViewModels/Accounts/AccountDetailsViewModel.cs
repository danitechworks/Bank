namespace Web.ViewModels.Accounts
{
    public class AccountDetailsViewModel
    {
        public int AccountId { get; set; }
        public decimal Balance { get; set; }
        public bool HasMore { get; set; }
        public bool OldestFirst { get; set; }
        public List<AccountTransactionViewModel> Transactions { get; set; } = new();
        public List<string> CustomerNames { get; set; } = new();
    }
}
