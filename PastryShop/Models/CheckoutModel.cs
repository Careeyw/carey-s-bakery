namespace PastryShop.Models
{
    public class CheckoutModel
    {
        public string ProductName { get; set; } = string.Empty;

        public string Image { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int Quantity { get; set; } = 1;

        public string CustomerName { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public decimal TotalAmount => Price * Quantity;
    }
}