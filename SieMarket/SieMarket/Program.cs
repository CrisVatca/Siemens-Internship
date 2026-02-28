using System;
using SieMarket.Models;
using SieMarket.Services;

namespace SieMarket
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║     SieMarket Order System Demo        ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.WriteLine();

            var orderService = new OrderService();

            CreateTestData(orderService);

            TestFinalPriceCalculation();

            TestTopSpendingCustomer(orderService);

            TestPopularProducts(orderService);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static void CreateTestData(OrderService orderService)
        {
            Console.WriteLine("Creating test data...\n");

            var alice = new Customer(1, "Alice Johnson", "alice@email.com");

            // Alice's first order (750€ - qualifies for discount)
            var order1 = new Order(1, alice);
            order1.AddItem(new OrderItem(1, "Laptop", 1, 600.00m));
            order1.AddItem(new OrderItem(2, "Wireless Mouse", 2, 25.00m));
            order1.AddItem(new OrderItem(3, "Mechanical Keyboard", 1, 100.00m));
            alice.Orders.Add(order1);

            // Alice's second order (600€ - qualifies for discount)
            var order2 = new Order(2, alice);
            order2.AddItem(new OrderItem(4, "Tablet", 1, 450.00m));
            order2.AddItem(new OrderItem(5, "Wireless Headphones", 1, 150.00m));
            alice.Orders.Add(order2);

            var bob = new Customer(2, "Bob Smith", "bob@email.com");

            // Bob's order (400€ - NO discount)
            var order3 = new Order(3, bob);
            order3.AddItem(new OrderItem(6, "Monitor", 1, 300.00m));
            order3.AddItem(new OrderItem(7, "Wireless Mouse", 1, 25.00m));
            order3.AddItem(new OrderItem(8, "USB-C Cable", 3, 25.00m));
            bob.Orders.Add(order3);

            var charlie = new Customer(3, "Charlie Brown", "charlie@email.com");

            // Charlie's order (250€ - NO discount)
            var order4 = new Order(4, charlie);
            order4.AddItem(new OrderItem(9, "Wireless Headphones", 1, 150.00m));
            order4.AddItem(new OrderItem(10, "Phone Case", 2, 25.00m));
            order4.AddItem(new OrderItem(11, "Screen Protector", 2, 25.00m));
            charlie.Orders.Add(order4);

            orderService.AddCustomer(alice);
            orderService.AddCustomer(bob);
            orderService.AddCustomer(charlie);

            Console.WriteLine("Created 3 customers with 4 orders total\n");
        }

        static void TestFinalPriceCalculation()
        {
            Console.WriteLine("════════════════════════════════════════");
            Console.WriteLine("  TASK 2.2: Final Price Calculation");
            Console.WriteLine("════════════════════════════════════════\n");

            // Test Case 1: Order over 500€ (should get 10% discount)
            var testOrder1 = new Order(99, null);
            testOrder1.AddItem(new OrderItem(1, "Test Product 1", 1, 400.00m));
            testOrder1.AddItem(new OrderItem(2, "Test Product 2", 1, 200.00m));

            Console.WriteLine("Test Order 1 (600€ total):");
            Console.WriteLine($"  Subtotal:           €{testOrder1.GetSubtotal():N2}");
            Console.WriteLine($"  Qualifies for 10%?: {testOrder1.QualifiesForDiscount()}");
            Console.WriteLine($"  Discount Amount:    €{testOrder1.GetDiscountAmount():N2}");
            Console.WriteLine($"  Final Price:        €{testOrder1.CalculateFinalPrice():N2}");
            Console.WriteLine();

            // Test Case 2: Order under 500€ (no discount)
            var testOrder2 = new Order(100, null);
            testOrder2.AddItem(new OrderItem(3, "Test Product 3", 1, 300.00m));
            testOrder2.AddItem(new OrderItem(4, "Test Product 4", 1, 100.00m));

            Console.WriteLine("Test Order 2 (400€ total):");
            Console.WriteLine($"  Subtotal:           €{testOrder2.GetSubtotal():N2}");
            Console.WriteLine($"  Qualifies for 10%?: {testOrder2.QualifiesForDiscount()}");
            Console.WriteLine($"  Discount Amount:    €{testOrder2.GetDiscountAmount():N2}");
            Console.WriteLine($"  Final Price:        €{testOrder2.CalculateFinalPrice():N2}");
            Console.WriteLine();

            // Test Case 3: Exactly 500€ (no discount - must EXCEED 500)
            var testOrder3 = new Order(101, null);
            testOrder3.AddItem(new OrderItem(5, "Test Product 5", 1, 500.00m));

            Console.WriteLine("Test Order 3 (exactly 500€):");
            Console.WriteLine($"  Subtotal:           €{testOrder3.GetSubtotal():N2}");
            Console.WriteLine($"  Qualifies for 10%?: {testOrder3.QualifiesForDiscount()}");
            Console.WriteLine($"  Final Price:        €{testOrder3.CalculateFinalPrice():N2}");
            Console.WriteLine();
        }

        static void TestTopSpendingCustomer(OrderService orderService)
        {
            Console.WriteLine("════════════════════════════════════════");
            Console.WriteLine("  TASK 2.3: Top Spending Customer");
            Console.WriteLine("════════════════════════════════════════\n");

            Console.WriteLine("Customer Spending Summary:");
            foreach (var customer in orderService.GetAllCustomers())
            {
                decimal total = 0;
                foreach (var order in customer.Orders)
                {
                    total += order.CalculateFinalPrice();
                }
                Console.WriteLine($"  {customer.Name}: €{total:N2}");
            }
            Console.WriteLine();

            string topSpender = orderService.FindTopSpendingCustomer();
            Console.WriteLine($"TOP SPENDING CUSTOMER: {topSpender}");
            Console.WriteLine();
        }

        static void TestPopularProducts(OrderService orderService)
        {
            Console.WriteLine("════════════════════════════════════════");
            Console.WriteLine("  TASK 2.4 (BONUS): Popular Products");
            Console.WriteLine("════════════════════════════════════════\n");

            // Get all popular products
            var popularProducts = orderService.GetPopularProducts();

            Console.WriteLine("All Products by Quantity Sold:");
            int rank = 1;
            foreach (var product in popularProducts)
            {
                Console.WriteLine($"  {rank}. {product.Key}: {product.Value} units");
                rank++;
            }
            Console.WriteLine();

            // Get top 3 products
            var top3 = orderService.GetTopProducts(3);
            Console.WriteLine("TOP 3 MOST POPULAR PRODUCTS:");
            for (int i = 0; i < top3.Count; i++)
            {
                Console.WriteLine($"  #{i + 1}: {top3[i].ProductName} ({top3[i].Quantity} units sold)");
            }
            Console.WriteLine();
        }
    }
}
