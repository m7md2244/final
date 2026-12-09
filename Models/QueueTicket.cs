using BankAccountManagementSystem.Enums;
using System;

namespace BankAccountManagementSystem.Models
{
    /// <summary>A customer's place in the teller queue.</summary>
    public class QueueTicket
    {
        public int TicketNumber { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public TicketPriority Priority { get; set; }
        public DateTime IssuedAt { get; set; }

        public QueueTicket(int ticketNumber, int customerId, string customerName, TicketPriority priority, DateTime issuedAt)
        {
            TicketNumber = ticketNumber;
            CustomerId = customerId;
            CustomerName = customerName;
            Priority = priority;
            IssuedAt = issuedAt;
        }

        public override string ToString()
        {
            return $"Ticket #{TicketNumber} - {CustomerName} (ID {CustomerId}) [{Priority}] - {IssuedAt:HH:mm:ss}";
        }
    }
}
