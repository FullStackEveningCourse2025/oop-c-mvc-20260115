using Microsoft.AspNetCore.Mvc;

namespace oop_c_mvc_20260115.Controllers
{
    public class ColoursController : Controller
    {
        public IActionResult Index()
        {
            //Lazy<string> rainbowColours = new(() =>
            //{
            //    // Simulate a time-consuming operation
            //    System.Threading.Thread.Sleep(2000);
            //    return "Red, Orange, Yellow, Green, Blue, Indigo, Violet";
            //});

            var rainbowColors = new[] { "Red", "Orange", "Yellow", "Green", "Blue", "Indigo", "Violet", "Purple" };



            return View(rainbowColors);
        }
    }
}
