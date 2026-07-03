using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WeddingMarketPlace.Data;
using WeddingMarketPlace.Models;
using WeddingMarketPlace.Services;

namespace WeddingMarketPlace.Controllers
{
    public class VendorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly EmailService _emailService;

        public VendorController(
            ApplicationDbContext context,
            IWebHostEnvironment environment,
            EmailService emailService)
        {
            _context = context;
            _environment = environment;
            _emailService = emailService;
        }

        // GET: /Vendor/Register
        public async Task<IActionResult> Register()
        {
            ViewBag.Categories = await _context.Categories
                .Where(c => c.ParentCategoryId == null
                    && c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.Cities = await _context.Cities
                .Where(c => c.IsActive)
                .Include(c => c.State)
                .OrderBy(c => c.Name)
                .AsNoTracking()
                .ToListAsync();

            return View();
        }

        // POST: /Vendor/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            Vendor vendor, IFormFile? coverPhoto)
        {
            ModelState.Remove("Status");
            ModelState.Remove("Photos");
            ModelState.Remove("Inquiries");
            ModelState.Remove("Reviews");
            ModelState.Remove("Wishlists");
            ModelState.Remove("Category");
            ModelState.Remove("Phone");

            if (ModelState.IsValid)
            {
                // Check if vendor email already exists
                if (!string.IsNullOrEmpty(vendor.Email))
                {
                    var existingVendor = await _context.Vendors
                        .AnyAsync(v => v.Email == vendor.Email);

                    if (existingVendor)
                    {
                        TempData["Error"] =
                            "A vendor with this email is " +
                            "already registered.";

                        ViewBag.Categories = await _context.Categories
                            .Where(c => c.ParentCategoryId == null
                                && c.IsActive)
                            .OrderBy(c => c.DisplayOrder)
                            .AsNoTracking()
                            .ToListAsync();

                        ViewBag.Cities = await _context.Cities
                            .Where(c => c.IsActive)
                            .Include(c => c.State)
                            .OrderBy(c => c.Name)
                            .AsNoTracking()
                            .ToListAsync();

                        return View(vendor);
                    }
                }

                // Check if business name already exists
                var existingBusiness = await _context.Vendors
                    .AnyAsync(v =>
                        v.BusinessName == vendor.BusinessName
                        && v.City == vendor.City);

                if (existingBusiness)
                {
                    TempData["Error"] =
                        "A business with this name already " +
                        "exists in this city.";

                    ViewBag.Categories = await _context.Categories
                        .Where(c => c.ParentCategoryId == null
                            && c.IsActive)
                        .OrderBy(c => c.DisplayOrder)
                        .AsNoTracking()
                        .ToListAsync();

                    ViewBag.Cities = await _context.Cities
                        .Where(c => c.IsActive)
                        .Include(c => c.State)
                        .OrderBy(c => c.Name)
                        .AsNoTracking()
                        .ToListAsync();

                    return View(vendor);
                }

                // Upload cover photo
                if (coverPhoto != null &&
                    coverPhoto.Length > 0)
                {
                    var uploadsFolder = Path.Combine(
                        _environment.WebRootPath,
                        "uploads", "vendors");

                    Directory.CreateDirectory(uploadsFolder);

                    var fileName = Guid.NewGuid().ToString()
                        + Path.GetExtension(
                            coverPhoto.FileName);

                    var filePath = Path.Combine(
                        uploadsFolder, fileName);

                    using (var stream = new FileStream(
                        filePath, FileMode.Create))
                    {
                        await coverPhoto.CopyToAsync(stream);
                    }

                    vendor.CoverPhotoUrl =
                        "/uploads/vendors/" + fileName;
                }

                vendor.Status = "Pending";
                vendor.CreatedAt = DateTime.UtcNow;
                vendor.UpdatedAt = DateTime.UtcNow;

                _context.Vendors.Add(vendor);
                await _context.SaveChangesAsync();

                // Load category name for email
                var category = await _context.Categories
                    .FindAsync(vendor.CategoryId);

                // Send email in background
                var vendorEmail = vendor.Email ?? "";
                var vendorName = vendor.BusinessName;
                var vendorCity = vendor.City;
                var catName = category?.Name ??
                    "Wedding Vendor";

                _ = Task.Run(async () =>
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(vendorEmail))
                        {
                            await _emailService
                                .SendVendorRegistrationAsync(
                                    vendorEmail,
                                    vendorName,
                                    vendorCity,
                                    catName);
                        }
                    }
                    catch { }
                });

                TempData["Success"] =
                    "Registration submitted! We will " +
                    "review and activate your profile " +
                    "within 24-48 hours.";

                return RedirectToAction(nameof(ThankYou));
            }

            ViewBag.Categories = await _context.Categories
                .Where(c => c.ParentCategoryId == null
                    && c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.Cities = await _context.Cities
                .Where(c => c.IsActive)
                .Include(c => c.State)
                .OrderBy(c => c.Name)
                .AsNoTracking()
                .ToListAsync();

            return View(vendor);
        }

        // GET: /Vendor/ThankYou
        public IActionResult ThankYou()
        {
            return View();
        }

        // GET: /Vendor/List
        public async Task<IActionResult> List(
            string? city, string? category,
            decimal? minPrice, decimal? maxPrice)
        {
            var query = _context.Vendors
                .Include(v => v.Category)
                .Include(v => v.Photos)
                .Where(v => v.Status == "Active")
                .AsQueryable();

            if (!string.IsNullOrEmpty(city))
                query = query.Where(v =>
                    v.City.ToLower() == city.ToLower());

            if (!string.IsNullOrEmpty(category))
                query = query.Where(v =>
                    v.Category!.Slug == category);

            if (minPrice.HasValue)
                query = query.Where(v =>
                    v.StartingPrice >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(v =>
                    v.StartingPrice <= maxPrice.Value);

            var vendors = await query
                .AsNoTracking()
                .AsSplitQuery()
                .OrderByDescending(v => v.AverageRating)
                .ToListAsync();

            ViewBag.Categories = await _context.Categories
                .Where(c => c.ParentCategoryId == null
                    && c.IsActive)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.Cities = await _context.Cities
                .Where(c => c.IsActive)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.CurrentCity = city;
            ViewBag.CurrentCategory = category;

            return View(vendors);
        }

        // GET: /Vendor/Detail/5
        public async Task<IActionResult> Detail(int id)
        {
            var vendor = await _context.Vendors
                .Include(v => v.Category)
                .Include(v => v.Photos)
                .Include(v => v.Reviews
                    .Where(r => r.Status == "Approved"))
                .AsSplitQuery()
                .FirstOrDefaultAsync(v =>
                    v.Id == id && v.Status == "Active");

            if (vendor == null) return NotFound();

            vendor.TotalViews++;
            await _context.SaveChangesAsync();

            return View(vendor);
        }

        // GET: /Vendor/Search
        public async Task<IActionResult> Search(
            string? q, string? city)
        {
            var query = _context.Vendors
                .Include(v => v.Category)
                .Include(v => v.Photos)
                .Where(v => v.Status == "Active")
                .AsQueryable();

            if (!string.IsNullOrEmpty(q))
            {
                query = query.Where(v =>
                    v.BusinessName.Contains(q) ||
                    v.Description!.Contains(q) ||
                    v.Category!.Name.Contains(q) ||
                    v.City.Contains(q));
            }

            if (!string.IsNullOrEmpty(city))
            {
                query = query.Where(v =>
                    v.City.ToLower() == city.ToLower());
            }

            var results = await query
                .AsNoTracking()
                .AsSplitQuery()
                .OrderByDescending(v => v.AverageRating)
                .ToListAsync();

            ViewBag.SearchQuery = q;
            ViewBag.SearchCity = city;

            return View(results);
        }
    }
}