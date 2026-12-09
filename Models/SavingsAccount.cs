using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BankAccountManagementSystem.Enums;

namespace BankAccountManagementSystem.Models
{
    public class SavingsAccount : Account
    {
        public decimal InterestRate { get; set; }


        public SavingsAccount(int accountId, int customerId, decimal balance, AccountStatus status, decimal interestRate)
            : base(accountId, customerId, balance, status, AccountType.Savings)
        {
            InterestRate = interestRate;
        }

        public decimal CalculateInterest()
        {
            return Balance * InterestRate;
        }

        public override string DisplayAccount()
        {
            return base.DisplayAccount() + $", Interest Rate: {InterestRate}";
        }
    }
}