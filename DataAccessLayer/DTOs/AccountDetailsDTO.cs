using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.DTOs
{
    public class AccountDetailsDTO
    {
        public int AccountId { get; set; }
        public decimal Balance { get; set; }

        public bool HasMore { get; set; }
        public List<AccountTransactionDTO> Transactions { get; set; } = new();
        public List<string> CustomerNames { get; set; } = new();

    }
}
