using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EarthCove.Classes
{
    public class User : Person
    {
        // Properties
        public string Mobile { get; private set; }
        public string Address { get; private set; }

        // Constructor
        public User(int id, string name, string email, string password, string mobile, string address)
            : base(id, name, email, password) // Call base class constructor
        {
            Mobile = mobile;
            Address = address;
        }
    }
}
