using System.ComponentModel.DataAnnotations;

namespace Web.ViewModels.Home

{
    public class CountryStatsViewModel
    {
        [Display(Name = "Country")]
        public string Country { get; set; }

        [Display(Name = "Customer Count")]
        public int CustomerCount { get; set; }
    }
}
