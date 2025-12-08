namespace gadgetmart_backend.Server.Models
{
    public class GetCategoryDto
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; }
        public List<GetGadgetDto>? Gadgets { get; set; }
    }
}
