using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WeddingMarketPlace.Data;
using WeddingMarketPlace.Models;
using WeddingMarketPlace.Services;

namespace WeddingMarketPlace.Controllers
{
    public class InquiryController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;

        public InquiryController(
            ApplicationDbContext context,
            EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // POST: /Inquiry/SendInquiry
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendInquiry(
            Inquiry inquiry)
        {
            ModelState.Remove("Vendor");
            ModelState.Remove("Status");

            if (ModelState.IsValid)
            {
                inquiry.Status = "New";
                inquiry.CreatedAt = DateTime.UtcNow;

                _context.Inquiries.Add(inquiry);
                await _context.SaveChangesAsync();

                // Load vendor details for emails
                var vendor = await _context.Vendors
                    .FirstOrDefaultAsync(v =>
                        v.Id == inquiry.VendorId);

                // Send inquiry notification to vendor
                // Send emails in background
                var vendorCopy = vendor;
                var inquiryCopy = inquiry;

                _ = Task.Run(async () =>
                {
                    try
                    {
                        if (vendorCopy != null &&
                            !string.IsNullOrEmpty(vendorCopy.Email))
                        {
                            await _emailService
                                .SendInquiryToVendorAsync(
                                    vendorCopy.Email,
                                    vendorCopy.BusinessName,
                                    inquiryCopy.FamilyName,
                                    inquiryCopy.FamilyPhone,
                                    inquiryCopy.FamilyEmail ?? "",
                                    inquiryCopy.Message,
                                    inquiryCopy.EventDate,
                                    inquiryCopy.GuestCount);
                        }

                        if (!string.IsNullOrEmpty(
                            inquiryCopy.FamilyEmail))
                        {
                            await _emailService
                                .SendInquiryConfirmationAsync(
                                    inquiryCopy.FamilyEmail,
                                    inquiryCopy.FamilyName,
                                    vendorCopy?.BusinessName
                                        ?? "Vendor",
                                    vendorCopy?.City ?? "");
                        }
                    }
                    catch { }
                });

                // Send confirmation to family
                try
                {
                    if (!string.IsNullOrEmpty(
                        inquiry.FamilyEmail))
                    {
                        await _emailService
                            .SendInquiryConfirmationAsync(
                                inquiry.FamilyEmail,
                                inquiry.FamilyName,
                                vendor?.BusinessName
                                    ?? "Vendor",
                                vendor?.City ?? "");
                    }
                }
                catch { }

                TempData["Success"] =
                    "Inquiry sent successfully! " +
                    "The vendor will contact you soon.";
            }
            else
            {
                TempData["Error"] =
                    "Please fill all required fields.";
            }

            return RedirectToAction("Detail", "Vendor",
                new { id = inquiry.VendorId });
        }
    }
}