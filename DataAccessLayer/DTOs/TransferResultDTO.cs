using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.DTOs
{
    public class TransferResultDTO
    {
        public AccountTransactionDTO SenderTransaction { get; set; } = new();
        public AccountTransactionDTO ReceiverTransaction { get; set; } = new();
    }
}
