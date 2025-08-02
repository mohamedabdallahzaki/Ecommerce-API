namespace Shared.OrderDTo
{
    public class OrderItemDTO
    {
        public string ProductName { get; set; } = default!;

        public string ProductIUrl { get; set; } = default!;

        public decimal Price {  get; set; }

        public int Quantity { get; set; }
    }
}