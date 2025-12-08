using System.ComponentModel;

namespace gadgetmart_backend.Server.Models
{
    //[Table("GADGET")]
    public class Gadget
    {
        public int GadgetId { get; set; }

        public int CategoryId { get; set; }

        public required string Description { get; set; }

        public required string Brand { get; set; }

        public  decimal price { get; set; }

        //public string ImageUrl { get; set; }

        public int StockQuantity { get; set; }

        public DateTime DateAdded { get; set; } = DateTime.Now;

        public virtual Category? Category { get; set; }
        public virtual ICollection<GadgetImage>? Images { get; set; }
    }
}
