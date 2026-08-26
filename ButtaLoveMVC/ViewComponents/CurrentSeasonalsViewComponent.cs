using ButtaLoveMVC.Data;
using ButtaLoveMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ButtaLoveMVC.ViewComponents
{
    public class CurrentSeasonalsViewComponent(AppDbContext db) : ViewComponent
    {
        private readonly AppDbContext _db = db;

        public async Task<IViewComponentResult> InvokeAsync()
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

            CurrentSeasonalsViewModel vModel = new()
            {
                Seasonals = await _db.Products
                .Include(pc => pc.Category)
                .Include(p => p.Images.Where(i => i.IsMain))
                .Include(pwu => pwu.WeightPrices)
                .Where(p => p.Season == season).Take(8).ToListAsync(),

                Populars = await _db.Products
                .Include(pc => pc.Category)
                .Include(pi => pi.Images)
                .Include(pwu => pwu.WeightPrices)
                .OrderByDescending(p => p.OrderItems.Sum(oi => oi.Quantity))
                .Take(8)
                .ToListAsync()
            };

            return View(vModel);
        }
    }
}
