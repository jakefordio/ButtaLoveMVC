using ButtaLoveMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ButtaLoveMVC.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            //get the home page viewmodel display stuff ready
            HomeViewModel vModel = new()
            {
                //keep up with current seasonal heading for homepage
                CurrentSeason = DateTime.Now.Month switch
                {
                    >= 3 and <= 5 => "Spring &#x1F33C; Fever",
                    >= 6 and <= 8 => "Sweet &#x2600; Summertime",
                    >= 9 and <= 11 => "Fall &#x1F341; Foliage",
                    _ => "Wintergreen U+F56E warmth"
                }
            };

            ViewData["Title"] = $"Welcome!";

            return View(vModel);
        }
    }
}
