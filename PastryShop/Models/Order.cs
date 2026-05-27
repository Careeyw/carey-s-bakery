using System;
using System.ComponentModel.DataAnnotations.Schema;


namespace PastryShop.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string CustomerName { get; set; } = "";

        public string PhoneNumber { get; set; } = "";

        public string ProductName { get; set; } = "";

        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public string PaymentStatus { get; set; } = "Pending";

        public DateTime OrderDate { get; set; }
            = DateTime.Now;
    }
}