using Microsoft.AspNetCore.Mvc;

namespace PastryShop.Controllers
{
    public class PastriesController : Controller
    {
        public IActionResult Index(string category)
        {
            ViewBag.Category = category;
            return View();
        }
    }
}