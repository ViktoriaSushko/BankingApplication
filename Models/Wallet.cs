using System;
using System.Collections.Generic;
using System.Text;

namespace BankingApplication.Models
{
    public class Wallet
    {
        public Guid UserId { get; set; }
        public string Name { get; set; }
        public decimal Balance { get; set; }
        public Guid CurrencyId { get; set; }
        public Currency Currency { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
    }
}
