using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PriceQuote.Models;

namespace PriceQuote.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View(new PriceQuoteObjects());
        }
        [HttpPost]
        public IActionResult Index(PriceQuoteObjects model)
        {
            return View(model);
		}
		public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
