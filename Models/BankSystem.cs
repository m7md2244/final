using BankAccountManagementSystem.DataStructures;
using BankAccountManagementSystem.Enums;
using BankAccountManagementSystem.Helpers;
using System;

namespace BankAccountManagementSystem.Models
{
    /// <summary>
    /// Core of the application. Every collection is a data structure from the course:
    ///   Customers / Accounts   -> SinglyLinkedList (Module 4)
    ///   Transactions           -> DoublyLinkedList (Module 4)
    ///   UndoStack              -> LinkedStack (Module 5)
    ///   ServiceQueue           -> LinkedPriorityQueue (Module 5)
    ///   RecentActivity         -> LinkedQueue (Module 5)
    ///   Counters               -> CircularLinkedList (Module 4)
    ///   Totals / searches      -> recursion (Module 6)
    /// </summary>
    public class BankSystem
    {
        private const int MaxActivityItems = 8;

        public SinglyLinkedList<Customer> Customers;
        public SinglyLinkedList<Account> Accounts;
        public DoublyLinkedList<Transaction> Transactions;

        public LinkedStack<Transaction> UndoStack;
        public LinkedPriorityQueue<QueueTicket> ServiceQueue;
        public LinkedQueue<string> RecentActivity;
        public CircularLinkedList<string> Counters;

        private int nextTicketNumber = 1;

        public int CustomerCount { get { return Customers.Count; } }
        public int AccountCount { get { return Accounts.Count; } }
        public int TransactionCount { get { return Transactions.Count; } }

        public BankSystem()
        {
            Customers = new SinglyLinkedList<Customer>();
            Accounts = new SinglyLinkedList<Account>();
            Transactions = new DoublyLinkedList<Transaction>();

            UndoStack = new LinkedStack<Transaction>();
            ServiceQueue = new LinkedPriorityQueue<QueueTicket>();
            RecentActivity = new LinkedQueue<string>();

            Counters = new CircularLinkedList<string>();
            Counters.Add("Counter 1");
            Counters.Add("Counter 2");
            Counters.Add("Counter 3");
        }

        // ---------------- Basic operations ----------------

        public void AddCustomer(Customer customer)
        {
            Customers.AddLast(customer);
            LogActivity("Customer added: " + customer.Name);
        }

        public void AddAccount(Account account)
        {
            Accounts.AddLast(account);
            LogActivity($"Account {account.AccountId} created ({account.Type})");
        }

        /// <summary>Records a NEW operation: it goes to the history and onto the undo stack.</summary>
        public void AddTransaction(Transaction transaction)
        {
            Transactions.AddLast(transaction);
            UndoStack.Push(transaction);
            LogActivity($"{transaction.Type} of {transaction.Amount} on account {transaction.AccountId}");
        }

        public Account FindAccountById(int accountId)
        {
            return Accounts.Find(a => a.AccountId == accountId);
        }

        /// <summary>Same search, implemented recursively.</summary>
        public Account FindAccountByIdRecursive(int accountId)
        {
            return Accounts.FindRecursive(a => a.AccountId == accountId);
        }

        public Customer FindCustomerById(int customerId)
        {
            return Customers.Find(c => c.Id == customerId);
        }

        public bool FreezeAccount(int accountId)
        {
            Account account = FindAccountById(accountId);

            if (account == null)
                return false;

            account.Status = AccountStatus.Frozen;
            LogActivity($"Account {accountId} frozen");
            return true;
        }

        public bool UnfreezeAccount(int accountId)
        {
            Account account = FindAccountById(accountId);

            if (account == null)
                return false;

            account.Status = AccountStatus.Active;
            LogActivity($"Account {accountId} unfrozen");
            return true;
        }

        // ---------------- Undo (Stack) ----------------

        /// <summary>
        /// Reverses the most recent operation of this session. The latest operation is always the last
        /// node of the history, so removing it is O(1).
        /// </summary>
        public bool UndoLastTransaction(out string message)
        {
            if (UndoStack.IsEmpty)
            {
                message = "Nothing to undo.";
                return false;
            }

            Transaction t = UndoStack.Peek();
            Account account = FindAccountById(t.AccountId);

            if (account == null)
            {
                message = "The account of this transaction no longer exists.";
                return false;
            }

            if (t.Type == TransactionType.Deposit)
            {
                account.Balance -= t.Amount;
            }
            else if (t.Type == TransactionType.Withdraw)
            {
                account.Balance += t.Amount;
            }
            else // Transfer: money goes back from the receiver to the sender
            {
                Account receiver = FindAccountById(t.ToAccountId);
                if (receiver == null)
                {
                    message = "The receiver account of this transfer no longer exists.";
                    return false;
                }
                account.Balance += t.Amount;
                receiver.Balance -= t.Amount;
            }

            UndoStack.Pop();
            if (Transactions.Last != null && ReferenceEquals(Transactions.Last.Data, t))
                Transactions.RemoveLast();
            else
                Transactions.RemoveNode(Transactions.FindNode(x => ReferenceEquals(x, t)));

            SaveData();
            LogActivity($"UNDO {t.Type} of {t.Amount} (account {t.AccountId})");
            message = $"Undone: {t.Type} of {t.Amount} on account {t.AccountId}.";
            return true;
        }

        // ---------------- Teller queue (Priority Queue + Circular List) ----------------

        public QueueTicket IssueTicket(Customer customer, TicketPriority priority)
        {
            QueueTicket ticket = new QueueTicket(nextTicketNumber, customer.Id, customer.Name, priority, DateTime.Now);
            nextTicketNumber++;
            ServiceQueue.Enqueue(ticket, (int)priority);
            LogActivity($"Ticket #{ticket.TicketNumber} issued to {customer.Name} [{priority}]");
            return ticket;
        }

        /// <summary>Serves the next customer and assigns the next counter in round-robin order.</summary>
        public bool CallNextCustomer(out QueueTicket ticket, out string counter)
        {
            ticket = null;
            counter = null;

            if (ServiceQueue.IsEmpty)
                return false;

            ticket = ServiceQueue.Dequeue();
            counter = Counters.Next();
            LogActivity($"Ticket #{ticket.TicketNumber} ({ticket.CustomerName}) called to {counter}");
            return true;
        }

        // ---------------- Activity feed (Queue) ----------------

        public void LogActivity(string text)
        {
            RecentActivity.Enqueue(DateTime.Now.ToString("HH:mm:ss") + "  " + text);
            while (RecentActivity.Count > MaxActivityItems)
                RecentActivity.Dequeue();
        }

        // ---------------- Reports (Recursion) ----------------

        public decimal GetTotalBalance()
        {
            return Accounts.SumRecursive(a => a.Balance);
        }

        public int CountAccountsByStatus(AccountStatus status)
        {
            return Accounts.CountRecursive(a => a.Status == status);
        }

        // ---------------- Files ----------------

        public void LoadData()
        {
            FileManager.LoadCustomers(Customers);
            FileManager.LoadAccounts(Accounts);
            FileManager.LoadTransactions(Transactions);
        }

        public void SaveData()
        {
            FileManager.SaveCustomers(Customers);
            FileManager.SaveAccounts(Accounts);
            FileManager.SaveTransactions(Transactions);
        }
    }
}
