namespace SieMarket.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public OrderItem(int orderItemId, string productName, int quantity, decimal unitPrice)
        {
            OrderItemId = orderItemId;
            ProductName = productName;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }

        public OrderItem()
        {
        }

        public decimal GetItemTotal()
        {
            return Quantity * UnitPrice;
        }
    }
}
