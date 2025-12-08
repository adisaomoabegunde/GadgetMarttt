namespace gadgetmart_backend.Server.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public string StripeSessionId { get; set; } = "";
        public string CustomerEmail { get; set; } = "";
        public string CustomerName { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string City { get; set; } = "";
        public string PostalCode { get; set; } = "";
        public string StreetAddress { get; set; } = "";
        public string Country { get; set; } = "";

        public long TotalAmount { get; set; } // In Kobo (Stripe currency unit)
        public bool Paid { get; set; }

        public List<OrderItem> Items { get; set; } = new  List<OrderItem>();
    }
}
