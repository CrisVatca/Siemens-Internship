using System.Collections.Generic;

namespace SieMarket.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public List<Order> Orders { get; set; }

        public Customer(int customerId, string name, string email)
        {
            CustomerId = customerId;
            Name = name;
            Email = email;
            Orders = new List<Order>();
        }

        public Customer()
        {
            Orders = new List<Order>();
        }
    }
}
