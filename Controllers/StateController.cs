using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WeddingMarketPlace.Data;
using WeddingMarketPlace.Models;

using Microsoft.AspNetCore.Authorization;

namespace WeddingMarketPlace.Controllers
{
    [Authorize(Roles = "Admin")]
    public class StateController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StateController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /State
        public async Task<IActionResult> Index()
        {
            var states = await _context.States
                .Include(s => s.Cities)
                .OrderBy(s => s.Name)
                .ToListAsync();

            return View(states);
        }

        // GET: /State/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /State/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(State state)
        {
            if (ModelState.IsValid)
            {
                state.Slug = state.Name.ToLower()
                    .Replace(" ", "-");

                _context.States.Add(state);
                await _context.SaveChangesAsync();

                TempData["Success"] = "State added successfully!";
                return RedirectToAction(nameof(Index));
            }

            return View(state);
        }

        // POST: /State/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var state = await _context.States
                .Include(s => s.Cities)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (state == null) return NotFound();

            if (state.Cities.Any())
            {
                TempData["Error"] = "Cannot delete — cities exist under this state!";
                return RedirectToAction(nameof(Index));
            }

            _context.States.Remove(state);
            await _context.SaveChangesAsync();

            TempData["Success"] = "State deleted!";
            return RedirectToAction(nameof(Index));
        }
    }
}