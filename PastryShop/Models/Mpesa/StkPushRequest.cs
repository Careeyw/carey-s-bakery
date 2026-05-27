namespace PastryShop.Models.Mpesa
{
    public class StkPushRequest
    {
        public string PhoneNumber { get; set; } = "";
        public decimal Amount { get; set; }
    }
}