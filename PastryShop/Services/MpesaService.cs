using System.Net.Http.Headers;
using System.Text;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace PastryShop.Services
{
    public class MpesaService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public MpesaService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        // GET ACCESS TOKEN
        public async Task<string> GetAccessToken()
        {
            var consumerKey =
                _configuration["Mpesa:ConsumerKey"];

            var consumerSecret =
                _configuration["Mpesa:ConsumerSecret"];

            var credentials =
                Convert.ToBase64String(
                    Encoding.UTF8.GetBytes(
                        $"{consumerKey}:{consumerSecret}"
                    ));

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Basic",
                    credentials
                );

            var response =
                await _httpClient.GetAsync(
                    "https://sandbox.safaricom.co.ke/oauth/v1/generate?grant_type=client_credentials"
                );

            var json =
                await response.Content.ReadAsStringAsync();

            dynamic result =
                JsonConvert.DeserializeObject(json);

            return result.access_token;
        }

        // SEND MPESA STK PUSH
        public async Task<string> SendStkPush(
            string phoneNumber,
            decimal amount)
        {
            var accessToken =
                await GetAccessToken();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    accessToken
                );

            var shortcode =
                _configuration["Mpesa:ShortCode"];

            var passkey =
                _configuration["Mpesa:PassKey"];

            var callbackUrl =
                _configuration["Mpesa:CallbackUrl"];

            var timestamp =
                DateTime.Now.ToString("yyyyMMddHHmmss");

            var password =
                Convert.ToBase64String(
                    Encoding.UTF8.GetBytes(
                        shortcode + passkey + timestamp
                    ));

            // Convert phone format
            if (phoneNumber.StartsWith("0"))
            {
                phoneNumber =
                    "254" + phoneNumber.Substring(1);
            }

            var payload = new
            {
                BusinessShortCode = shortcode,
                Password = password,
                Timestamp = timestamp,
                TransactionType =
                    "CustomerPayBillOnline",
                Amount = amount,
                PartyA = phoneNumber,
                PartyB = shortcode,
                PhoneNumber = phoneNumber,
                CallBackURL = callbackUrl,
                AccountReference = "PastryShop",
                TransactionDesc =
                    "Pastry Purchase"
            };

            var json =
                JsonConvert.SerializeObject(payload);

            var content =
                new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json"
                );

            var response =
                await _httpClient.PostAsync(
                    "https://sandbox.safaricom.co.ke/mpesa/stkpush/v1/processrequest",
                    content
                );

            return await response
                .Content
                .ReadAsStringAsync();
        }
    }
}