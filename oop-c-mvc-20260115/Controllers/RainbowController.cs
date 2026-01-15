using Microsoft.AspNetCore.Mvc;

namespace oop_c_mvc_20260115.Controllers
{
    public class RainbowController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
