namespace Web.ViewModels.Accounts
{
    public class AccountDetailsViewModel
    {
        public int AccountId { get; set; }
        public decimal Balance { get; set; }

        public bool HasMore { get; set; }
        public List<AccountDetailsViewModel> Transactions { get; set; } = new();
    }
}
