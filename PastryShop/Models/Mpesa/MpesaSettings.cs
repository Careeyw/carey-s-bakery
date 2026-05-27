namespace PastryShop.Models.Mpesa
{
    public class MpesaSettings
    {
        public string ConsumerKey { get; set; } = "";
        public string ConsumerSecret { get; set; } = "";
        public string ShortCode { get; set; } = "";
        public string PassKey { get; set; } = "";
        public string CallbackUrl { get; set; } = "";
    }
}