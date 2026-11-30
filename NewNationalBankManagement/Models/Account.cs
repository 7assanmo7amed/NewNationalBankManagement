using System;
using System.Collections.Generic;
using System.Text;

namespace NewNationalBankManagement.Models
{
    public class Account
    {
        public string AccountNumber { get; set; }
        public decimal CurrentBalance { get; set; }
        public string AccountType { get; set; }
        public DateTime OpeningDate { get; set; }

        public string BranchCode { get; set; }
        public Branch Branch { get; set; }

        public ICollection<CustomerAccount> CustomerAccounts
        { get; set; } = new List<CustomerAccount>();

        public ICollection<Transaction> Transactions
        { get; set; } = new List<Transaction>();
    }
}
