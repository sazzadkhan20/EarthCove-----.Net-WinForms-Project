using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EarthCove.Classes
{
    public class Admin : Person
    {
        // Properties
        public float Balance { get; private set; }
        public int TotalOrders { get; private set; }

        // Constructor
        public Admin(int id, string name, string email, string password, float balance, int totalOrders)
            : base(id, name, email, password) // Call base class constructor
        {
            Balance = balance;
            TotalOrders = totalOrders;
        }

        // Method to update balance
        public void UpdateBalance(float amount)
        {
            Balance += amount;
        }

        // Method to update total orders
        public void IncrementOrders()
        {
            TotalOrders++;
        }
    }
}
