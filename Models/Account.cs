
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BankAccountManagementSystem.Enums;

namespace BankAccountManagementSystem.Models
{
    public class Account
    {
        public int AccountId { get; set; }
        public int CustomerId { get; set; }
        public decimal Balance { get; set; }
        public AccountStatus Status { get; set; }
        public AccountType Type { get; set; }

        public Account()
        {
        }

        public Account(int accountId, int customerId, decimal balance, AccountStatus status, AccountType type)
        {
            AccountId = accountId;
            CustomerId = customerId;
            Balance = balance;
            Status = status;
            Type = type;
        }

        public virtual void Deposit(decimal amount)
        {
            Balance += amount;
        }

        public virtual bool Withdraw(decimal amount)
        {
            if (Status == AccountStatus.Frozen)
                return false;

            if (amount > Balance)
                return false;

            Balance -= amount;
            return true;
        }

        public virtual string DisplayAccount()
        {
            return $"Account ID: {AccountId}, Customer ID: {CustomerId}, Type: {Type}, Balance: {Balance}, Status: {Status}";
        }
    }
}
