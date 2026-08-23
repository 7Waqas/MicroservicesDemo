namespace OrderService.DTOs
{
    public class OrderCreateDto
    {
        public string? productName { get; set; }
        public int Quatity { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
