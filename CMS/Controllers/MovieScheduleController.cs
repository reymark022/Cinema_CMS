using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CMS.Data;
using CMS.Models;

namespace CMS.Controllers
{
    public class MovieScheduleController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MovieScheduleController(ApplicationDbContext context)
        {
            _context = context;
        }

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

        // GET: MovieSchedule/Create
        public IActionResult Create()
        {
            // 1. Get all movies for the dropdown
            ViewBag.Movies = new SelectList(_context.Movies, "Id", "Title");

            // 2. Get all halls and include their Cinema name so it's clear
            var hallList = _context.Halls
                .Include(h => h.Cinema)
                .Select(h => new {
                    Id = h.Id,
                    FullName = (h.Cinema != null ? h.Cinema.Name : "Unknown") + " - " + h.Name
                }).ToList();

            ViewBag.Halls = new SelectList(hallList, "Id", "FullName");

            return View();
        }

        // POST: MovieSchedule/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MovieId,HallId,ShowTime,TicketPrice")] MovieSchedule schedule)
        {
            // Check if the data is valid
            if (ModelState.IsValid)
            {
                _context.Add(schedule);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // IMPORTANT: If we reach here, validation failed. 
            // We MUST reload the dropdowns or the View will crash with a "Null" error.
            ViewBag.Movies = new SelectList(_context.Movies, "Id", "Title", schedule.MovieId);

            var hallList = _context.Halls
                .Include(h => h.Cinema)
                .Select(h => new {
                    Id = h.Id,
                    FullName = (h.Cinema != null ? h.Cinema.Name : "Unknown") + " - " + h.Name
                }).ToList();
            ViewBag.Halls = new SelectList(hallList, "Id", "FullName", schedule.HallId);

            return View(schedule);
        }
    }
}