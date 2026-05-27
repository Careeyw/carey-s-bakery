using Microsoft.AspNetCore.Mvc;
using CareysBakery.Models;

namespace CareysBakery.Controllers
{
    public class CartController : Controller
    {
        // Temporary cart list
        private static List<CartItem> cartItems =
            new List<CartItem>();

        // CART PAGE
        public IActionResult Index()
        {
            return View(cartItems);
        }

        // ADD TO CART
        public IActionResult AddToCart(
            string name,
            decimal price,
            string image,
            bool buyNow = false)
        {
            var existingItem =
                cartItems.FirstOrDefault(x => x.Name == name);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cartItems.Add(new CartItem
                {
                    Name = name,
                    Price = price,
                    Image = image,
                    Quantity = 1
                });
            }

            return RedirectToAction("Index");
        }
    }
}