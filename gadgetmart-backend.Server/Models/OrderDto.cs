namespace gadgetmart_backend.Server.Models
{
    public class OrderDto
    {
        public int OrderId { get; set; }
        public string StripeSessionId { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public string CustomerEmail { get; set; } = "";
        public string City { get; set; } = "";
        public string PostalCode { get; set; } = "";
        public string StreetAddress { get; set; } = "";
        public string Country { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public bool Paid { get; set; }
        public long TotalAmountKobo { get; set; }
        public decimal TotalAmountNaira  { get; set; }
        public List<OrderItemDto> items { get; set; } = new();
    }
}
