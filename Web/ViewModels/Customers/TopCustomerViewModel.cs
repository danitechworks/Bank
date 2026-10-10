using System.ComponentModel.DataAnnotations;

namespace Web.ViewModels.Customers
{
    public class TopCustomerViewModel
    {
        public int CustomerId { get; set; }
        public string Name { get; set; } = "";
        public decimal TotalBalance { get; set; }

    }
}
