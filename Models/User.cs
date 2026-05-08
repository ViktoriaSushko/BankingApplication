using System;
using System.Collections.Generic;
using System.Text;

namespace BankingApplication.Models
{
    public class User
    {
        public Guid Id { get; set; } //1
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public ICollection<Wallet> Wallets { get; set; }
    }
   

    

    

   
}
