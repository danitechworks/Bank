namespace DataAccessLayer.DTOs
{
    public class CountryStatsDTO
    {
        public string Country { get; set; }
        public int CustomerCount { get; set; }
        public int AccountCount { get; set; }
        public decimal TotalBalance { get; set; }
    }
}
