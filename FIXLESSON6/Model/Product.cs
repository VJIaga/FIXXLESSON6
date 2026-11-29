namespace FIXLESSON6.Model
{
    public class Product
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public string ImageUrl { get; set; }

        public Product()
        {
            Name = string.Empty;
            Description = string.Empty;
            Category = string.Empty;
            ImageUrl = string.Empty;
        }
    }
}