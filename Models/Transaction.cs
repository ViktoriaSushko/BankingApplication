using System;
using System.Collections.Generic;
using System.Text;

namespace BankingApplication.Models
{
    public enum TransactionType
    {
        Income = 1,
        Expense = 2
    }

    public class Transaction
    {
        public Guid Id { get; set; } //1
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; }
        public TransactionType Type { get; set; }
        public string Comment { get; set; }
        public Guid WalletId { get; set; }
        public Wallet Wallet { get; set; }
        public Guid? IncomeSourceId { get; set; }
        public IncomeSource IncomeSource { get; set; }
        public Guid ExpenseCategoryId { get; set; }
        public ExpenseCategory ExpenseCategory { get; set; }
    }
}
