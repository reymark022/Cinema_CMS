using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CMS.Data;
using CMS.Models;

namespace CMS.Controllers
{
    public class CinemaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CinemaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. FIXED: Added the Index method so /Cinema/ loads correctly
        public async Task<IActionResult> Index()
        {
            var cinemas = await _context.Cinemas.Include(c => c.Halls).ToListAsync();
            return View(cinemas);
        }

        // GET: Cinema/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Cinema/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Location,Description")] Cinema cinema)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cinema);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cinema);
        }

        // --- HALL MANAGEMENT ---

        public async Task<IActionResult> ManageHalls(int id)
        {
            var cinema = await _context.Cinemas
                .Include(c => c.Halls)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (cinema == null) return NotFound();
            return View(cinema);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddHall(int id, string Name)
        {
            if (!string.IsNullOrEmpty(Name))
            {
                var hall = new Hall
                {
                    CinemaId = id,
                    Name = Name,
                    HallType = "Standard",
                    TotalRows = 5,
                    SeatsPerRow = 10
                };
                _context.Halls.Add(hall);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ManageHalls), new { id = id });
        }

        // --- SEAT MAP ---

        public async Task<IActionResult> SeatMap(int hallId)
        {
            var hall = await _context.Halls
                .Include(h => h.Cinema)
                .FirstOrDefaultAsync(h => h.Id == hallId);

            if (hall == null) return NotFound();

            ViewBag.BlockedSeats = await _context.BlockedSeats
                .Where(b => b.HallId == hallId)
                .ToListAsync();

            return View(hall);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleBlockSeat(int hallId, string rowName, int seatNumber)
        {
            var existing = await _context.BlockedSeats
                .FirstOrDefaultAsync(b => b.HallId == hallId && b.RowName == rowName && b.SeatNumber == seatNumber);

            if (existing != null)
                _context.BlockedSeats.Remove(existing);
            else
                _context.BlockedSeats.Add(new BlockedSeat { HallId = hallId, RowName = rowName, SeatNumber = seatNumber, Reason = "Maintenance" });

            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}