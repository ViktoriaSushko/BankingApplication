using System;
using System.Collections.Generic;
using System.Text;

namespace BankingApplication.Models
{
    public class Currency
    {
        public Guid Id { get; set; } //1
        public string Code { get; set; }
        public string Name { get; set; }
        public string Symbol { get; set; }
    }
}
