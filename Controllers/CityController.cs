using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WeddingMarketPlace.Data;
using WeddingMarketPlace.Models;

using Microsoft.AspNetCore.Authorization;

namespace WeddingMarketPlace.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CityController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CityController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /City/Index/5 (stateId)
        public async Task<IActionResult> Index(int id)
        {
            var state = await _context.States
                .Include(s => s.Cities)
                    .ThenInclude(c => c.Localities)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (state == null) return NotFound();

            ViewBag.StateId = id;
            ViewBag.StateName = state.Name;

            return View(state.Cities.ToList());
        }

        // POST: /City/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(City city)
        {
            ModelState.Remove("Slug");
            ModelState.Remove("State");

            if (ModelState.IsValid)
            {
                city.Slug = city.Name.ToLower()
                    .Replace(" ", "-");
                city.IsActive = true;

                _context.Cities.Add(city);
                await _context.SaveChangesAsync();

                TempData["Success"] = "City added successfully!";
            }

            return RedirectToAction(nameof(Index),
                new { id = city.StateId });
        }

        // POST: /City/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var city = await _context.Cities
                .Include(c => c.Localities)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (city == null) return NotFound();

            int stateId = city.StateId;

            _context.Cities.Remove(city);
            await _context.SaveChangesAsync();

            TempData["Success"] = "City deleted!";
            return RedirectToAction(nameof(Index),
                new { id = stateId });
        }

        // POST: /City/AddLocality
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddLocality(int cityId,
            string name, int stateId)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                var locality = new Locality
                {
                    Name = name,
                    CityId = cityId
                };

                _context.Localities.Add(locality);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Locality added!";
            }

            return RedirectToAction(nameof(Index),
                new { id = stateId });
        }

        // POST: /City/DeleteLocality
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteLocality(int id, int stateId)
        {
            var locality = await _context.Localities.FindAsync(id);

            if (locality != null)
            {
                _context.Localities.Remove(locality);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Locality deleted!";
            }

            return RedirectToAction(nameof(Index),
                new { id = stateId });
        }
    }
}