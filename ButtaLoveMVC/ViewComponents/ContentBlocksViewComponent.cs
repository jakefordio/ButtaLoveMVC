using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ButtaLoveMVC.Data;

namespace ButtaLoveMVC.ViewComponents
{
    public class ContentBlocksViewComponent(AppDbContext db) : ViewComponent
    {
        private readonly AppDbContext _db = db;

        public async Task<IViewComponentResult> InvokeAsync(string pageSlug)
        {
            // 1. Find the page by its slug
            var page = await _db.AppPages
                .Include(p => p.ContentBlocks)
                .FirstOrDefaultAsync(p => p.Slug == pageSlug && p.IsPublished);

            if (page == null)
            {
                return Content(string.Empty);
            }

            // 2. Return the list of blocks to the component's view
            var blocks = page.ContentBlocks.OrderBy(cb => cb.OrderOnPage).ToList();
            return View(blocks);
        }
    }
}
