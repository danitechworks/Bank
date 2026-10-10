namespace Web.ViewModels.Home
{
    public class HomeIndexViewModel
    {
        public List<CountryStatsViewModel> Countries { get; set; } = new List<CountryStatsViewModel>();
        public int TotalCustomers => Countries.Sum(c => c.CustomerCount);

        public int TotalAccounts => Countries.Sum(c => c.AccountCount);

        public decimal TotalBalance => Countries.Sum(c => c.TotalBalance);  
    }
}
