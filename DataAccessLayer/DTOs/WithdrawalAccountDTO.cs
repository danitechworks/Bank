using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.DTOs
{
    public class WithdrawalAccountDTO
    {
        public int AccountId { get; set; }

        public decimal Balance { get; set; }
        public List<string> CustomerNames { get; set; } = new();
    }
}
