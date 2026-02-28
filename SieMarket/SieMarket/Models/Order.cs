using System;
using System.Collections.Generic;
using System.Linq;

namespace SieMarket.Models
{
    public class Order
    {
        private const decimal DISCOUNT_THRESHOLD = 500m;
        private const decimal DISCOUNT_PERCENTAGE = 0.10m; // 10%

        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public Customer Customer { get; set; }
        public List<OrderItem> Items { get; set; }

        public Order(int orderId, Customer customer)
        {
            OrderId = orderId;
            Customer = customer;
            OrderDate = DateTime.Now;
            Items = new List<OrderItem>();
        }

        public Order()
        {
            Items = new List<OrderItem>();
            OrderDate = DateTime.Now;
        }

        public void AddItem(OrderItem item)
        {
            Items.Add(item);
        }

        public decimal GetSubtotal()
        {
            decimal subtotal = 0;

            foreach (var item in Items)
            {
                subtotal += item.GetItemTotal();
            }

            return subtotal;
        }

        public decimal CalculateFinalPrice()
        {
            decimal subtotal = GetSubtotal();

            if (subtotal > DISCOUNT_THRESHOLD)
            {
                decimal discountAmount = subtotal * DISCOUNT_PERCENTAGE;

                decimal finalPrice = subtotal - discountAmount;

                return finalPrice;
            }

            return subtotal;
        }

        public bool QualifiesForDiscount()
        {
            return GetSubtotal() > DISCOUNT_THRESHOLD;
        }

        public decimal GetDiscountAmount()
        {
            decimal subtotal = GetSubtotal();

            if (subtotal > DISCOUNT_THRESHOLD)
            {
                return subtotal * DISCOUNT_PERCENTAGE;
            }

            return 0m;
        }
    }
}
