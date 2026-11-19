namespace DataAccessLayer.DTOs
{
    public class TransferResultDTO
    {
        public AccountTransactionDTO SenderTransaction { get; set; } = new();
        public AccountTransactionDTO ReceiverTransaction { get; set; } = new();
    }
}
