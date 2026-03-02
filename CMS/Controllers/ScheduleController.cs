using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CMS.Data;
using CMS.Models;

namespace CMS.Controllers
{
    public class ScheduleController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ScheduleController(ApplicationDbContext context)
        {
            _context = context;
        }

        // List all schedules
        public async Task<IActionResult> Index()
        {
            var schedules = await _context.MovieSchedules
                .Include(s => s.Movie)
                .Include(s => s.Hall)
                .ThenInclude(h => h.Cinema)
                .OrderBy(s => s.ShowTime)
                .ToListAsync();
            return View(schedules);
        }

        // Form to create a schedule
        public async Task<IActionResult> Create()
        {
            // Prepare dropdown lists for the View
            ViewBag.Movies = new SelectList(await _context.Movies.ToListAsync(), "Id", "Title");
            ViewBag.Halls = await _context.Halls
                .Include(h => h.Cinema)
                .Select(h => new {
                    Id = h.Id,
                    DisplayText = h.Cinema.Name + " - " + h.Name
                }).ToListAsync();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MovieSchedule schedule)
        {
            if (ModelState.IsValid)
            {
                _context.Add(schedule);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(schedule);
        }
    }
}