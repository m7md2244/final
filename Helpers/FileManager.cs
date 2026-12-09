using BankAccountManagementSystem.DataStructures;
using BankAccountManagementSystem.Enums;
using BankAccountManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace BankAccountManagementSystem.Helpers
{
    /// <summary>Saves and loads the linked lists to simple text files (one record per line, fields separated by |).</summary>
    public class FileManager
    {
        private static string GetPath(string fileName)
        {
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            Directory.CreateDirectory(folder);
            return Path.Combine(folder, fileName);
        }

        private static string Money(decimal value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        // ---------------- Customers ----------------

        public static void SaveCustomers(SinglyLinkedList<Customer> customers)
        {
            List<string> lines = new List<string>();
            foreach (Customer c in customers)
                lines.Add($"{c.Id}|{c.Name}|{c.Phone}");

            File.WriteAllLines(GetPath("customers.txt"), lines);
        }

        public static void LoadCustomers(SinglyLinkedList<Customer> customers)
        {
            string path = GetPath("customers.txt");
            if (!File.Exists(path))
                return;

            customers.Clear();
            foreach (string line in File.ReadAllLines(path))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split('|');
                int id;
                if (parts.Length < 3 || !int.TryParse(parts[0], out id))
                    continue;

                customers.AddLast(new Customer(id, parts[1], parts[2]));
            }
        }

        // ---------------- Accounts ----------------
        // Format: id|customerId|balance|status|type|extra   (extra = interest rate or overdraft limit)

        public static void SaveAccounts(SinglyLinkedList<Account> accounts)
        {
            List<string> lines = new List<string>();
            foreach (Account a in accounts)
            {
                string extra = "";
                SavingsAccount savings = a as SavingsAccount;
                CurrentAccount current = a as CurrentAccount;
                if (savings != null)
                    extra = Money(savings.InterestRate);
                else if (current != null)
                    extra = Money(current.OverdraftLimit);

                lines.Add($"{a.AccountId}|{a.CustomerId}|{Money(a.Balance)}|{a.Status}|{a.Type}|{extra}");
            }

            File.WriteAllLines(GetPath("accounts.txt"), lines);
        }

        public static void LoadAccounts(SinglyLinkedList<Account> accounts)
        {
            string path = GetPath("accounts.txt");
            if (!File.Exists(path))
                return;

            accounts.Clear();
            foreach (string line in File.ReadAllLines(path))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                try
                {
                    string[] parts = line.Split('|');
                    if (parts.Length < 5)
                        continue;

                    int id = int.Parse(parts[0]);
                    int customerId = int.Parse(parts[1]);
                    decimal balance = decimal.Parse(parts[2], CultureInfo.InvariantCulture);
                    AccountStatus status = (AccountStatus)Enum.Parse(typeof(AccountStatus), parts[3]);
                    AccountType type = (AccountType)Enum.Parse(typeof(AccountType), parts[4]);

                    decimal extra = 0m;
                    bool hasExtra = parts.Length > 5 &&
                        decimal.TryParse(parts[5], NumberStyles.Number, CultureInfo.InvariantCulture, out extra);

                    // rebuild the correct subclass so Savings/Current behaviour is kept after loading
                    Account account;
                    if (type == AccountType.Savings)
                        account = new SavingsAccount(id, customerId, balance, status, hasExtra ? extra : 0.05m);
                    else
                        account = new CurrentAccount(id, customerId, balance, status, hasExtra ? extra : 1000m);

                    accounts.AddLast(account);
                }
                catch (FormatException)
                {
                    // skip a corrupted line instead of crashing
                }
            }
        }

        // ---------------- Transactions ----------------
        // Format: id|accountId|type|amount|date|toAccountId

        public static void SaveTransactions(DoublyLinkedList<Transaction> transactions)
        {
            List<string> lines = new List<string>();
            foreach (Transaction t in transactions)
            {
                lines.Add($"{t.TransactionId}|{t.AccountId}|{t.Type}|{Money(t.Amount)}|" +
                          $"{t.Date.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}|{t.ToAccountId}");
            }

            File.WriteAllLines(GetPath("transactions.txt"), lines);
        }

        public static void LoadTransactions(DoublyLinkedList<Transaction> transactions)
        {
            string path = GetPath("transactions.txt");
            if (!File.Exists(path))
                return;

            transactions.Clear();
            foreach (string line in File.ReadAllLines(path))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                try
                {
                    string[] parts = line.Split('|');
                    if (parts.Length < 5)
                        continue;

                    Transaction t = new Transaction();
                    t.TransactionId = int.Parse(parts[0]);
                    t.AccountId = int.Parse(parts[1]);
                    t.Type = (TransactionType)Enum.Parse(typeof(TransactionType), parts[2]);
                    t.Amount = decimal.Parse(parts[3], CultureInfo.InvariantCulture);
                    t.Date = DateTime.Parse(parts[4], CultureInfo.InvariantCulture);
                    t.ToAccountId = parts.Length > 5 ? int.Parse(parts[5]) : 0;
                    transactions.AddLast(t);
                }
                catch (FormatException)
                {
                    // skip a corrupted line instead of crashing
                }
            }
        }
    }
}
