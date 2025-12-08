namespace gadgetmart_backend.Server.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }

        public int OrderId { get; set; }
        public Order? Order { get; set; }

        public int GadgetId { get; set; }
        public string? Name { get; set; }
        public long UnitPrice { get; set; } // In Kobo
        public int Quantity { get; set; }
    }
}
