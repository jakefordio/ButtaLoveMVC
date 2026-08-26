using ButtaLoveMVC.Data;
using ButtaLoveMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ButtaLoveMVC.ViewComponents
{
    public class ShoppingCartViewComponent(AppDbContext db) : ViewComponent
    {
        private readonly AppDbContext _db = db;

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // 1. Get the current user securely from the session/cookie
            var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            //add any new cart items to the db first for this user

            ShoppingCartViewModel vModel = new()
            {
                // 2. Fetch the latest items from the database for this user
                // This ensures the cart is always in sync with the DB, 
                // even if the JS payload was missing something.
                CartItems = await _db.CartItems
                    .Include(ci => ci.Product)
                        .ThenInclude(p => p.Images)
                    .Where(ci => ci.AppUserId == userId)
                    .OrderByDescending(ci => ci.CreatedAt)
                    .Select(cio => new ShoppingCartViewModel.CartItemObj
                    {
                        ProductId = cio.ProductId,
                        Weight = cio.Weight,
                        Quantity = cio.Quantity,
                        Price = cio.Price
                    }).ToListAsync()
            };

            return View(vModel);
        }

    }
}