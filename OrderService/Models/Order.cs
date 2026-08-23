namespace OrderService.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string? productName { get; set; }
        public int Quatity { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime OrderTime { get; set; } = DateTime.UtcNow;
    }
}
