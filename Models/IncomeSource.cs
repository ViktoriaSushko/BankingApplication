using System;
using System.Collections.Generic;
using System.Text;

namespace BankingApplication.Models
{
    public class IncomeSource
    {
        public Guid Id { get; set; } //1
        public string Name { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; }
    }
}
