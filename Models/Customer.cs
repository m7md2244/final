using BankAccountManagementSystem.Models.BankAccountManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BankAccountManagementSystem.Models
{
    public class Customer : Person
    {
        public int Id { get; set; }
        public string Phone { get; set; }

        public Customer()
        {
        }

        public Customer(int id, string name, string phone) : base(name)
        {
            Id = id;
            Phone = phone;
        }

        public override string DisplayInfo()
        {
            return $"Customer ID: {Id}, Name: {Name}, Phone: {Phone}";
        }
    }
}
