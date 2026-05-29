namespace ServerDB.DTO
{
    public class UpdateProductDto
    {
        public string Name { get; set; }

        public string Category { get; set; }

        public string SubCategory { get; set; }

        public decimal Price { get; set; }

        public string Description { get; set; }
    }
}
