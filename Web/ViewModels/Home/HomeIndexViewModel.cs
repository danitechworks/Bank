namespace Web.ViewModels.Home
{
    public class HomeIndexViewModel
    {
        public List<CountryStatsViewModel> Countries { get; set; } = new List<CountryStatsViewModel>();
        public int TotalCustomers => Countries.Sum(c => c.CustomerCount);
    }
}
