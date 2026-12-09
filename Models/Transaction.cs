using BankAccountManagementSystem.Enums;
using System;

namespace BankAccountManagementSystem.Models
{
    public class Transaction
    {
        public int TransactionId { get; set; }
        public int AccountId { get; set; }
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }

        // Receiver account of a transfer (0 for deposits and withdrawals). Needed to undo transfers.
        public int ToAccountId { get; set; }

        public Transaction()
        {
        }

        public Transaction(int transactionId, int accountId, TransactionType type, decimal amount, DateTime date, int toAccountId = 0)
        {
            TransactionId = transactionId;
            AccountId = accountId;
            Type = type;
            Amount = amount;
            Date = date;
            ToAccountId = toAccountId;
        }

        public string DisplayTransaction()
        {
            string text = $"Transaction ID: {TransactionId}, Account ID: {AccountId}, Type: {Type}, Amount: {Amount}, Date: {Date}";
            if (Type == TransactionType.Transfer)
                text += $", To Account: {ToAccountId}";
            return text;
        }
    }
}
