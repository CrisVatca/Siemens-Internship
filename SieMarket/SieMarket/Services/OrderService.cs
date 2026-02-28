using System.Collections.Generic;
using System.Linq;
using SieMarket.Models;

namespace SieMarket.Services
{
    public class OrderService
    {
        private List<Customer> _customers;

        public OrderService()
        {
            _customers = new List<Customer>();
        }

        public void AddCustomer(Customer customer)
        {
            _customers.Add(customer);
        }

        public List<Customer> GetAllCustomers()
        {
            return _customers;
        }

        public string FindTopSpendingCustomer()
        {
            if (_customers == null || _customers.Count == 0)
            {
                return null;
            }

            string topCustomerName = null;
            decimal highestSpending = 0;

            foreach (var customer in _customers)
            {
                decimal customerTotal = 0;

                if (customer.Orders != null)
                {
                    foreach (var order in customer.Orders)
                    {
                        customerTotal += order.CalculateFinalPrice();
                    }
                }

                if (customerTotal > highestSpending)
                {
                    highestSpending = customerTotal;
                    topCustomerName = customer.Name;
                }
            }

            return topCustomerName;
        }

        public string FindTopSpendingCustomerLinq()
        {
            if (_customers == null || !_customers.Any())
            {
                return null;
            }

            var topCustomer = _customers
                .Where(c => c.Orders != null && c.Orders.Any())
                .Select(c => new
                {
                    CustomerName = c.Name,
                    TotalSpent = c.Orders.Sum(o => o.CalculateFinalPrice())
                })
                .OrderByDescending(x => x.TotalSpent)
                .FirstOrDefault();

            return topCustomer?.CustomerName;
        }

        public Dictionary<string, int> GetPopularProducts()
        {
            var productQuantities = new Dictionary<string, int>();

            foreach (var customer in _customers)
            {
                if (customer.Orders == null)
                    continue;

                foreach (var order in customer.Orders)
                {
                    if (order.Items == null)
                        continue;

                    foreach (var item in order.Items)
                    {
                        if (productQuantities.ContainsKey(item.ProductName))
                        {
                            productQuantities[item.ProductName] += item.Quantity;
                        }
                        else
                        {
                            productQuantities[item.ProductName] = item.Quantity;
                        }
                    }
                }
            }

            var sortedProducts = productQuantities
                .OrderByDescending(p => p.Value)
                .ToDictionary(p => p.Key, p => p.Value);

            return sortedProducts;
        }

        public List<(string ProductName, int Quantity)> GetTopProducts(int count)
        {
            var allProducts = GetPopularProducts();

            var topProducts = new List<(string, int)>();

            int i = 0;
            foreach (var product in allProducts)
            {
                if (i >= count)
                    break;

                topProducts.Add((product.Key, product.Value));
                i++;
            }

            return topProducts;
        }
    }
}
