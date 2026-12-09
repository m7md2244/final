 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountManagementSystem.Models
{
    namespace BankAccountManagementSystem.Models
    {
        public class Person
        {
            public string Name { get; set; }

            public Person()
            {
            }

            public Person(string name)
            {
                Name = name;
            }

            public virtual string DisplayInfo()
            {
                return $"Name: {Name}";
            }
        }
    }
}
