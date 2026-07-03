using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WeddingMarketPlace.Data;
using WeddingMarketPlace.Models;

using Microsoft.AspNetCore.Authorization;

namespace WeddingMarketPlace.Controllers
{
    [Authorize]
    public class WishlistController : Controller
    {
        private readonly ApplicationDbContext _context;

        public WishlistController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: /Wishlist/Toggle
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Toggle(int vendorId)
        {
            var userName = User.Identity!.Name!;

            // Check if already in wishlist
            var existing = await _context.Wishlists
                .FirstOrDefaultAsync(w =>
                    w.FamilyName == userName &&
                    w.VendorId == vendorId);

            if (existing != null)
            {
                // Remove from wishlist
                _context.Wishlists.Remove(existing);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Removed from wishlist!";
            }
            else
            {
                // Add to wishlist
                var wishlist = new Wishlist
                {
                    VendorId = vendorId,
                    FamilyName = userName,
                    FamilyPhone = "",
                    CreatedAt = DateTime.UtcNow
                };

                _context.Wishlists.Add(wishlist);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Added to wishlist!";
            }

            return RedirectToAction("Detail", "Vendor",
                new { id = vendorId });
        }

        // GET: /Wishlist
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var userName = User.Identity!.Name!;

            var wishlists = await _context.Wishlists
                .Where(w => w.FamilyName == userName)
                .Include(w => w.Vendor)
                    .ThenInclude(v => v!.Category)
                .OrderByDescending(w => w.CreatedAt)
                .ToListAsync();

            return View(wishlists);
        }

        // POST: /Wishlist/Remove
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Remove(int id)
        {
            var wishlist = await _context.Wishlists
                .FindAsync(id);

            if (wishlist != null)
            {
                _context.Wishlists.Remove(wishlist);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Removed from wishlist!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}