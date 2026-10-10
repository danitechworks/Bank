using System.ComponentModel.DataAnnotations;

namespace Web.ViewModels.Home

{
    public class CountryStatsViewModel
    {
        [Display(Name = "Country")]
        public string Country { get; set; }

        [Display(Name = "Customer Count")]
        public int CustomerCount { get; set; }

        [Display(Name = "Account Count")]
        public int AccountCount { get; set; }

        [Display(Name = "Total Balance")]
        public decimal TotalBalance { get; set; }
    }
}
