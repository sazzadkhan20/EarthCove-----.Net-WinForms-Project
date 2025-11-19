using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EarthCove.Classes
{
    public class Provider : Person
    {
        // Properties
        public string Mobile { get; private set; }
        public string Type { get; private set; }
        public string Address { get; private set; }
        public float Balance { get; private set; }

        // Constructor
        public Provider(int id, string name, string email, string password, string mobile, string type, string address, float balance)
            : base(id, name, email, password) // Call base class constructor
        {
            Mobile = mobile;
            Type = type;
            Address = address;
            Balance = balance;
        }

        // Method to update balance
        public void UpdateBalance(float amount)
        {
            Balance += amount;
        }
    }
}
