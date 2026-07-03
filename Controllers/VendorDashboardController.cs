using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WeddingMarketPlace.Data;
using WeddingMarketPlace.Services;

using Microsoft.AspNetCore.Authorization;

namespace WeddingMarketPlace.Controllers
{
    [Authorize(Roles = "Vendor")]
    public class VendorDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;

        public VendorDashboardController(
            ApplicationDbContext context,
            EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // GET: /VendorDashboard/Index/5
        public async Task<IActionResult> Index(int id)
        {
            var vendor = await _context.Vendors
                .Include(v => v.Category)
                .Include(v => v.Inquiries)
                .Include(v => v.Reviews)
                .AsNoTracking()
                .AsSplitQuery()
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vendor == null) return NotFound();

            ViewBag.TotalInquiries =
                vendor.Inquiries.Count;
            ViewBag.NewInquiries = vendor.Inquiries
                .Count(i => i.Status == "New");
            ViewBag.TotalReviews =
                vendor.Reviews.Count;
            ViewBag.TotalViews = vendor.TotalViews;

            return View(vendor);
        }

        // GET: /VendorDashboard/Inquiries/5
        public async Task<IActionResult> Inquiries(int id)
        {
            var vendor = await _context.Vendors
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vendor == null) return NotFound();

            var inquiries = await _context.Inquiries
                .Where(i => i.VendorId == id)
                .OrderByDescending(i => i.CreatedAt)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.VendorId = id;
            ViewBag.VendorName = vendor.BusinessName;

            return View(inquiries);
        }

        // POST: /VendorDashboard/Reply
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reply(
            int inquiryId, int vendorId, string reply)
        {
            var inquiry = await _context.Inquiries
                .FindAsync(inquiryId);

            if (inquiry != null)
            {
                inquiry.VendorReply = reply;
                inquiry.VendorReplyDate = DateTime.UtcNow;
                inquiry.Status = "Responded";
                await _context.SaveChangesAsync();

                // Load vendor for email
                var vendor = await _context.Vendors
                    .FindAsync(vendorId);

                // Send reply email in background
                var vendorName = vendor?.BusinessName ?? "";
                var vendorPhone = vendor?.Phone ?? "";
                var vendorEmail = vendor?.Email ?? "";
                var familyEmail = inquiry.FamilyEmail ?? "";
                var familyName = inquiry.FamilyName;
                var originalMessage = inquiry.Message;
                var replyText = reply;

                _ = Task.Run(async () =>
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(familyEmail)
                            && !string.IsNullOrEmpty(vendorName))
                        {
                            await _emailService
                                .SendVendorReplyAsync(
                                    familyEmail,
                                    familyName,
                                    vendorName,
                                    originalMessage,
                                    replyText,
                                    vendorPhone);
                        }
                    }
                    catch { }
                });

                TempData["Success"] =
                    "Reply sent successfully! " +
                    "Family has been notified by email.";
            }

            return RedirectToAction(nameof(Inquiries),
                new { id = vendorId });
        }

        // POST: /VendorDashboard/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(
            int inquiryId, int vendorId, string status)
        {
            var inquiry = await _context.Inquiries
                .FindAsync(inquiryId);

            if (inquiry != null)
            {
                inquiry.Status = status;
                await _context.SaveChangesAsync();
                TempData["Success"] =
                    "Inquiry status updated!";
            }

            return RedirectToAction(nameof(Inquiries),
                new { id = vendorId });
        }
    }
}