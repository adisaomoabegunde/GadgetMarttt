using System.ComponentModel.DataAnnotations.Schema;

namespace gadgetmart_backend.Server.Models
{
    [Table("CATEGORY")]
    public class Category
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; }

        public virtual ICollection<Gadget>? Gadgets { get; set; }
    }
}
