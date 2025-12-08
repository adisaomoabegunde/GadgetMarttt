using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace gadgetmart_backend.Server.Models
{
    public class GadgetImage
    {
        [Key]
        public int ImageId { get; set; }

        //[ForeignKey("Gadget")]
        public int GadgetId { get; set; }

        public required string ImageUrl { get; set; }

        [JsonIgnore]
        public virtual Gadget? Gadget { get; set; }
    }
}
