using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WeddingMarketPlace.Data;
using WeddingMarketPlace.Models;
using WeddingMarketPlace.Services;

namespace WeddingMarketPlace.Controllers
{
    public class ReviewController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;

        public ReviewController(
            ApplicationDbContext context,
            EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // POST: /Review/Submit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(
            Review review)
        {
            ModelState.Remove("Vendor");
            ModelState.Remove("Status");

            if (!ModelState.IsValid)
            {
                TempData["Error"] =
                    "Please fill all required fields.";
                return RedirectToAction("Detail", "Vendor",
                    new { id = review.VendorId });
            }

            // =============================================
            // LAYER 2: SPAM DETECTION
            // =============================================

            // Check 1: Review too short
            if (review.ReviewText.Trim().Length < 10)
            {
                TempData["Error"] =
                    "Review is too short. Please write " +
                    "at least 10 characters.";
                return RedirectToAction("Detail", "Vendor",
                    new { id = review.VendorId });
            }

            // Check 2: Already reviewed this vendor
            var alreadyReviewed = await _context.Reviews
                .AnyAsync(r =>
                    r.VendorId == review.VendorId &&
                    r.ReviewerName == review.ReviewerName &&
                    r.Status != "Removed");

            if (alreadyReviewed)
            {
                TempData["Error"] =
                    "You have already reviewed this vendor.";
                return RedirectToAction("Detail", "Vendor",
                    new { id = review.VendorId });
            }

            // Check 3: Too many reviews in last 1 hour
            var oneHourAgo = DateTime.UtcNow.AddHours(-1);
            var recentCount = await _context.Reviews
                .CountAsync(r =>
                    r.ReviewerName == review.ReviewerName &&
                    r.CreatedAt >= oneHourAgo);

            if (recentCount >= 3)
            {
                TempData["Error"] =
                    "Too many reviews submitted. " +
                    "Please try again later.";
                return RedirectToAction("Detail", "Vendor",
                    new { id = review.VendorId });
            }

            // =============================================
            // LAYER 1: AUTO APPROVE
            // =============================================
            review.Status = "Approved";
            review.CreatedAt = DateTime.UtcNow;
            _context.Reviews.Add(review);

            // Update vendor rating
            var vendor = await _context.Vendors
                .FindAsync(review.VendorId);

            if (vendor != null)
            {
                var existingStats = await _context.Reviews
                    .Where(r =>
                        r.VendorId == review.VendorId &&
                        r.Status == "Approved")
                    .GroupBy(r => r.VendorId)
                    .Select(g => new
                    {
                        Count = g.Count(),
                        Avg = g.Average(r => r.Rating)
                    })
                    .FirstOrDefaultAsync();

                int newCount =
                    (existingStats?.Count ?? 0) + 1;
                double newSum =
                    ((existingStats?.Avg ?? 0) *
                    (existingStats?.Count ?? 0)) +
                    review.Rating;

                vendor.TotalReviews = newCount;
                vendor.AverageRating =
                    (decimal)(newSum / newCount);
                vendor.UpdatedAt = DateTime.UtcNow;
            }

            // Save everything in one call
            await _context.SaveChangesAsync();
            // Send review email in background
            var vendorCopy = vendor;
            var reviewCopy = review;

            _ = Task.Run(async () =>
            {
                try
                {
                    if (vendorCopy != null &&
                        !string.IsNullOrEmpty(vendorCopy.Email))
                    {
                        await _emailService
                            .SendReviewNotificationAsync(
                                vendorCopy.Email,
                                vendorCopy.BusinessName,
                                reviewCopy.ReviewerName,
                                reviewCopy.Rating,
                                reviewCopy.ReviewText);
                    }
                }
                catch { }
            });

            TempData["Success"] =
                "✅ Your review has been posted successfully!";

            return RedirectToAction("Detail", "Vendor",
                new { id = review.VendorId });
        }

        // POST: /Review/Report
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Report(
            int id, int vendorId, string reason)
        {
            var review = await _context.Reviews
                .FindAsync(id);

            if (review != null)
            {
                review.RemovalReason =
                    $"REPORTED: {reason}";
                review.Status = "Pending";
                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Review reported. Admin will " +
                    "review it shortly.";
            }

            return RedirectToAction("Detail", "Vendor",
                new { id = vendorId });
        }
    }
}