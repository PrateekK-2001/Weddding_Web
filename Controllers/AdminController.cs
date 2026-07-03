using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WeddingMarketPlace.Data;
using WeddingMarketPlace.Models;
using WeddingMarketPlace.Services;

using Microsoft.AspNetCore.Authorization;

namespace WeddingMarketPlace.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;

        public AdminController(
            ApplicationDbContext context,
            EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // GET: /Admin
        public async Task<IActionResult> Index()
        {
            ViewBag.TotalVendors = await _context.Vendors
                .CountAsync();
            ViewBag.PendingVendors = await _context.Vendors
                .CountAsync(v => v.Status == "Pending");
            ViewBag.ActiveVendors = await _context.Vendors
                .CountAsync(v => v.Status == "Active");
            ViewBag.TotalCategories = await _context.Categories
                .CountAsync(c => c.ParentCategoryId == null);
            ViewBag.TotalCities = await _context.Cities
                .CountAsync();
            ViewBag.TotalInquiries = await _context.Inquiries
                .CountAsync();
            ViewBag.TotalReviews = await _context.Reviews
                .CountAsync();
            ViewBag.PendingReviews = await _context.Reviews
                .CountAsync(r => r.Status == "Pending");

            return View();
        }

        // GET: /Admin/Vendors
        public async Task<IActionResult> Vendors(
            string? status)
        {
            var query = _context.Vendors
                .Include(v => v.Category)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(
                    v => v.Status == status);

            var vendors = await query
                .AsNoTracking()
                .AsSplitQuery()
                .OrderByDescending(v => v.CreatedAt)
                .ToListAsync();

            ViewBag.CurrentStatus = status;
            return View(vendors);
        }

        // GET: /Admin/VendorDetail/5
        public async Task<IActionResult> VendorDetail(int id)
        {
            var vendor = await _context.Vendors
                .Include(v => v.Category)
                .Include(v => v.Photos)
                .AsNoTracking()
                .AsSplitQuery()
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vendor == null) return NotFound();

            return View(vendor);
        }

        // POST: /Admin/Approve/5
        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var vendor = await _context.Vendors
                .FindAsync(id);
            if (vendor == null) return NotFound();

            vendor.Status = "Active";
            vendor.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Send approval email in background
            _ = Task.Run(async () =>
            {
                try
                {
                    if (!string.IsNullOrEmpty(vendor.Email))
                    {
                        await _emailService
                            .SendVendorApprovedAsync(
                                vendor.Email,
                                vendor.BusinessName,
                                vendor.Id);
                    }
                }
                catch { }
            });

            TempData["Success"] =
                $"'{vendor.BusinessName}' has been " +
                $"approved and is now live!";

            return RedirectToAction(nameof(Vendors),
                new { status = "Pending" });
        }

        // POST: /Admin/Reject/5
        [HttpPost]
        public async Task<IActionResult> Reject(
            int id, string reason)
        {
            var vendor = await _context.Vendors
                .FindAsync(id);
            if (vendor == null) return NotFound();

            vendor.Status = "Rejected";
            vendor.RejectionReason = reason;
            vendor.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            TempData["Error"] =
                $"'{vendor.BusinessName}' has been rejected.";

            return RedirectToAction(nameof(Vendors),
                new { status = "Pending" });
        }

        // POST: /Admin/Suspend/5
        [HttpPost]
        public async Task<IActionResult> Suspend(int id)
        {
            var vendor = await _context.Vendors
                .FindAsync(id);
            if (vendor == null) return NotFound();

            vendor.Status = "Suspended";
            vendor.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            TempData["Error"] =
                $"'{vendor.BusinessName}' has been suspended.";

            return RedirectToAction(nameof(Vendors));
        }

        // GET: /Admin/Reviews
        public async Task<IActionResult> Reviews(
            string? status)
        {
            var query = _context.Reviews
                .Include(r => r.Vendor)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(
                    r => r.Status == status);

            var reviews = await query
                .AsNoTracking()
                .AsSplitQuery()
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            ViewBag.CurrentStatus = status;
            return View(reviews);
        }

        // POST: /Admin/ApproveReview/5
        [HttpPost]
        public async Task<IActionResult> ApproveReview(
            int id)
        {
            var review = await _context.Reviews
                .Include(r => r.Vendor)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (review == null) return NotFound();

            review.Status = "Approved";

            var vendor = review.Vendor;
            var approvedReviews = await _context.Reviews
                .Where(r => r.VendorId == vendor!.Id
                    && r.Status == "Approved")
                .ToListAsync();

            vendor!.TotalReviews = approvedReviews.Count;
            vendor.AverageRating = approvedReviews.Any()
                ? (decimal)approvedReviews
                    .Average(r => r.Rating)
                : 0;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Review approved!";
            return RedirectToAction(nameof(Reviews),
                new { status = "Pending" });
        }

        // POST: /Admin/RemoveReview/5
        [HttpPost]
        public async Task<IActionResult> RemoveReview(
            int id)
        {
            var review = await _context.Reviews
                .FindAsync(id);
            if (review == null) return NotFound();

            review.Status = "Removed";
            await _context.SaveChangesAsync();

            TempData["Error"] = "Review has been removed.";
            return RedirectToAction(nameof(Reviews));
        }
    }
}