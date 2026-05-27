using Microsoft.AspNetCore.Mvc;
using PastryShop.Models;
using PastryShop.Services;

namespace PastryShop.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly MpesaService _mpesaService;

        public CheckoutController(MpesaService mpesaService)
        {
            _mpesaService = mpesaService;
        }

        // OPEN CHECKOUT PAGE
        public IActionResult Index(string name, decimal price, string image)
        {
            var model = new CheckoutModel
            {
                ProductName = name ?? "",
                Price = price,
                Image = image ?? "",
                Quantity = 1
            };

            return View(model);
        }

        // PLACE ORDER + MPESA
        [HttpPost]
        public async Task<IActionResult> PlaceOrder(CheckoutModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Phone))
            {
                TempData["Error"] = "Phone number is required.";
                return RedirectToAction("Index", new
                {
                    name = model.ProductName,
                    price = model.Price,
                    image = model.Image
                });
            }

            var totalAmount = model.Price * model.Quantity;

            var response = await _mpesaService.SendStkPush(
                model.Phone,
                totalAmount
            );

            TempData["Success"] = "M-Pesa STK push sent to your phone.";

            return RedirectToAction("Index", new
            {
                name = model.ProductName,
                price = model.Price,
                image = model.Image
            });
        }
    }
}