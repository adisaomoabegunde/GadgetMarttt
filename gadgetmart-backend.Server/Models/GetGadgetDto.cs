namespace gadgetmart_backend.Server.Models
{
    public class GetGadgetDto
    {
        public int GadgetId { get; set; }
        public int CategoryId { get; set; }
        public string Brand { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }

        public List<string> ImageUrls { get; set; }
    }
}
