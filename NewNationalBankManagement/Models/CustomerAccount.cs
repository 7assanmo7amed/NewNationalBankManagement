using System;
using System.Collections.Generic;
using System.Text;

namespace NewNationalBankManagement.Models
{
    public class CustomerAccount
    {
        public string AccountNumber { get; set; }
        public int CustomerId { get; set; }

        public string OwnershipType { get; set; }
        public DateTime OwnershipStartDate { get; set; }
        public string AccountStatus { get; set; }

        public Account Account { get; set; }
        public Customer Customer { get; set; }
    }
}
