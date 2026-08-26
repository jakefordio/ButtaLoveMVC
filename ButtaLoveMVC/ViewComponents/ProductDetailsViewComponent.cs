using ButtaLoveMVC.Data;
using ButtaLoveMVC.Models;
using ButtaLoveMVC.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ButtaLoveMVC.ViewComponents
{
    public class ProductDetailsViewComponent(AppDbContext db, UserManager<AppUser> userManager) : ViewComponent
    {
        private readonly AppDbContext _db = db;
        private readonly UserManager<AppUser> _userManager = userManager;

        public async Task<IViewComponentResult> InvokeAsync(int id)
        {
            //keep up with current season
            int currMonth = DateTime.Now.Month;
            string season = currMonth switch
            {
                >= 3 and <= 5 => "Spring &#x1F33C; Fever",
                >= 6 and <= 8 => "Sweet &#x2600; Summertime",
                >= 9 and <= 11 => "Fall &#x1F341; Foliage",
                _ => "Wintergreen U+F56E warmth"
            };


           AppUser? appUser = await _userManager.GetUserAsync((System.Security.Claims.ClaimsPrincipal)User);

            ProductDetailsViewModel vModel = new()
            {
                AppUserId = appUser?.Id,
                Product = await _db.Products
                    .Include(pc => pc.Category)
                    .Include(pi => pi.Images)
                    .Include(pwu => pwu.WeightPrices)
                    .Where(p => p.Id == id).FirstOrDefaultAsync()
            };
            return View(vModel);
        }
    }
}
