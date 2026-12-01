namespace OrderMessagingDemo.Models
{
    public class OrderRequest
    {
        public int OrderId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string ProductName { get; set; } = string.Empty;

        public decimal Amount { get; set; }
    }
}
