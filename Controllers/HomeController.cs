using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WeddingMarketPlace.Data;

namespace WeddingMarketPlace.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Categories = await _context.Categories
                .Where(c => c.ParentCategoryId == null
                    && c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();

            ViewBag.Cities = await _context.Cities
                .Where(c => c.IsActive)
                .Include(c => c.State)
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewBag.FeaturedVendors = await _context.Vendors
                .Where(v => v.Status == "Active")
                .Include(v => v.Category)
                .OrderByDescending(v => v.AverageRating)
                .Take(8)
                .AsNoTracking()
                .AsSplitQuery()
                .ToListAsync();

            return View();
        }
    }
}