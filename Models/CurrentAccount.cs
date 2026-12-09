using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BankAccountManagementSystem.Enums;

namespace BankAccountManagementSystem.Models
{
    public class CurrentAccount : Account
    {
        public decimal OverdraftLimit { get; set; }

        public CurrentAccount(int accountId, int customerId, decimal balance, AccountStatus status, decimal overdraftLimit)
            : base(accountId, customerId, balance, status, AccountType.Current)
        {
            OverdraftLimit = overdraftLimit;
        }

        public override bool Withdraw(decimal amount)
        {
            if (Status == AccountStatus.Frozen)
                return false;

            if (Balance - amount < -OverdraftLimit)  // Check if the withdrawal would exceed the overdraft limit " ( AI used ) "
                return false;

            Balance -= amount;
            return true;
        }

        public override string DisplayAccount()
        {
            return base.DisplayAccount() + $", Overdraft Limit: {OverdraftLimit}";
        }
    }
}
