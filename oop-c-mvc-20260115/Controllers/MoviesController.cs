using Microsoft.AspNetCore.Mvc;
using System;
using System.Data;
using System.Diagnostics.Metrics;

namespace oop_c_mvc_20260115.Controllers
{
    public class MoviesController : Controller
    {
        public IActionResult Index()
        {
            var movies = new[] {

"The Shawshank Redemption",
"Inception",
"The Godfather",
"The Matrix",
"Parasite",
};



            return View(movies);
        }
    }
}
