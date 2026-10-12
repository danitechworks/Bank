namespace Web.ViewModels.Customers
{
    public class CustomerSearchViewModel
    {
        public string? Name { get; set; }
        public string? City { get; set; }
        public int Page { get; set; } = 1;

        public bool HasPreviousPage => Page > 1;
        public bool HasNextPage { get; set; }

        public List<CustomerSearchResultViewModel> Customers { get; set; } = new();
    }
}
