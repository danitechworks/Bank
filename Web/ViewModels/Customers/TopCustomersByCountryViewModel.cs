namespace Web.ViewModels.Customers
{
    public class TopCustomersByCountryViewModel
    {
        public string Country { get; set; } = "";
        public List<TopCustomerViewModel> Customers { get; set; } = new();
    }
}
