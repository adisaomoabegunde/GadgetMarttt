namespace gadgetmart_backend.Server.Models
{
    public class AddCategorydto
    {
        public string CategoryName { get; set; }
        public virtual List<Gadget>? Gadgets { get; set; }


    }
}
