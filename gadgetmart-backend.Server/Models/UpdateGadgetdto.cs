namespace gadgetmart_backend.Server.Models
{
    public class UpdateGadgetdto
    {
        public int CategoryId { get; set; }

        public required string Description { get; set; }

        public required string Brand { get; set; }

        public decimal price { get; set; }
        public int StockQuantity { get; set; }

        public List<IFormFile>? ImageUrls { get; set; }
    }
}
