namespace gadgetmart_backend.Server.Models
{
    public class OrderItemDto
    {
        public int OrderItemId { get; set; }
        public int GadgetId { get; set; }
        public string Name { get; set; } = "";
        public int Quantity { get; set; }
        public long UnitPriceKobo { get; set; }
        public decimal UnitPriceNaira { get; set; }
    }
}
