namespace DataAccessLayer.DTOs
{
    public class DepositAccountDTO
    {
        public int AccountId { get; set; }

        public decimal Balance { get; set; }
        public List<string> CustomerNames { get; set; } = new();

    }
}
