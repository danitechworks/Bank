using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.DTOs
{
    public class WithdrawalDTO
    {
        public int AccountId { get; set; }
        public decimal Amount { get; set; }
        public string Operation { get; set; } = string.Empty;
    }
}
