using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.DTOs
{
    public class TopCustomerDTO
    {
        public int CustomerId { get; set; }
        public string Name { get; set; } = "";
        public decimal TotalBalance { get; set; }
    }
}
