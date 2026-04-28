using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Customer_Maintenance
    {
        public class Customer
        {  
            private int customerID;
            private string name;
            private string address;
            private string city;
            private string state;
            private string zipCode;

            public Customer() { }

            public Customer(int customerID, string name, string address, string city, string state, string zipCode)
            {
                this.customerID = customerID;
                this.name = name;
                this.address = address;
                this.city = city;
                this.state = state;
                this.zipCode = zipCode;
            }
            public int CustomerID
            {
                get { return customerID; }
                set { customerID = value; }
            }

            public string Name
            {
                get { return name; }
                set { name = value; }
            }

            public string Address
            {
                get { return address; }
                set { address = value; }
            }

            public string City
            {
                get { return city; }
                set { city = value; }
            }

            public string State
            {
                get { return state; }
                set { state = value; }
            }

            public string ZipCode
            {
                get { return zipCode; }
                set { zipCode = value; }
            }
        }
    }

