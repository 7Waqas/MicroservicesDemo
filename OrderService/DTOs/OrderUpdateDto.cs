namespace OrderService.DTOs
{
    public class OrderUpdateDto
    {
        public string? productName { get; set; }
        public int Quatity { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
