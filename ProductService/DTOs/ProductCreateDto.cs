namespace ProductService.DTOs
{
    public class ProductCreateDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public double Price { get; set; }
        public int StockQuatity { get; set; }
    }
}
