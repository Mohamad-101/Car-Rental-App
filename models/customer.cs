using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalWPF
{
    public class Customer
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string licenseid { get; set; }
        public double phonenumber { get; set; }

        public Customer(string name, int age, string licenseID, double phone)
        {
            Name = name;
            Age = age;
            licenseid = licenseID;
            phonenumber = phone;
        }
    }
}
