using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CMS.Models;

namespace CMS.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        // This static list acts as our Database. 
        private static List<Movie> _movieLibrary = new List<Movie>
    {
      new Movie {
        Id = 1,
        Title = "Spider-Man: No Way Home",
        Genre = "Superhero",
        Runtime = 148,
        ReleaseStatus = "Now Showing",
        AgeRating = "PG-13",
        Language = "English",
        Director = "Jon Watts",
        LeadCast = "Tom Holland, Zendaya, Benedict Cumberbatch",
        PosterUrl = "/images/spiderman_poster.jpeg",
        BannerUrl = "/images/spiderman_banner.jpeg",
        TrailerUrl = "https://www.youtube.com/embed/JfVOs4VSpmA",
        Synopsis = "With Spider-Man's identity now revealed, Peter asks Doctor Strange for help. When a spell goes wrong, dangerous foes from other worlds start to appear.",
        Rating = 3.5,
        Reviews = new List<Review>() // Initialize the review list
            },

      new Movie {
        Id = 11,
        Title = "Avengers: Infinity War",
        Genre = "Action Epic",
        Runtime = 149,
        ReleaseStatus = "Now Showing",
        AgeRating = "PG-13",
        Language = "English",
        Director = "Anthony Russo",
        LeadCast = "Robert Downey Jr., Chris Hemsworth, Mark Ruffalo",
        PosterUrl = "/images/avengers_poster.jpeg",
        BannerUrl = "/images/avengers_banner.jpeg",
        TrailerUrl = "https://www.youtube.com/embed/6ZfuNTqbHE8",
        Synopsis = "The Avengers and their allies must be willing to sacrifice all in an attempt to defeat the powerful Thanos before his blitz of devastation and ruin puts an end to the universe.",
        Rating = 4.8,
        Reviews = new List<Review>() // Initialize the review list
            },

      new Movie {
        Id = 1,
        Title = "Thor: Love and Thunder",
        Genre = "Adventure Epic",
        Runtime = 118,
        ReleaseStatus = "Now Showing",
        AgeRating = "PG-13",
        Language = "English",
        Director = "Taika Waititi",
        LeadCast = "Chris Hemsworth, Natalie Portman, Christian Bale",
        PosterUrl = "/images/thor_poster.jpeg",
        BannerUrl = "/images/thor_banner.jpeg",
        TrailerUrl = "https://www.youtube.com/embed/Go8nTmfrQd8?si",
        Synopsis = "Thor enlists the help of Valkyrie, Korg and ex-girlfriend Jane Foster to fight Gorr the God Butcher, who intends to make the gods extinct.",
        Rating = 5.0,
        Reviews = new List<Review>() // Initialize the review list
            },
      new Movie {
        Id = 1,
        Title = "Ant-Man and the Wasp: Quantumania",
        Genre = "Sci-Fi",
        Runtime = 124,
        ReleaseStatus = "Now Showing",
        AgeRating = "PG-13",
        Language = "English",
        Director = "Peyton Reed",
        LeadCast = "Paul Rudd, Evangeline Lilly, Michael Douglas",
        PosterUrl = "/images/ant_poster.jpeg",
        BannerUrl = "/images/ant_banner.jpeg",
        TrailerUrl = "https://www.youtube.com/embed/ZlNFpri-Y40?si=_0NofBYpykOsJBEO&amp",
        Synopsis = "Scott Lang and Hope Van Dyne are dragged into the Quantum Realm, along with Hope's parents and Scott's daughter Cassie. Together they must find a way to escape, but what secrets is Hope's mother hiding? And who is the mysterious Kang?",
        Rating = 4.8,
        Reviews = new List<Review>() // Initialize the review list
            },
      new Movie {
        Id = 1,
        Title = "Captain America: Civil War",
        Genre = "Action",
        Runtime = 147,
        ReleaseStatus = "Now Showing",
        AgeRating = "PG-13",
        Language = "English",
        Director = "Anthony Russo, Joe Russo",
        LeadCast = "Chris Evans, Robert Downey Jr, Scarlett Johansson",
        PosterUrl = "/images/captain_poster.jpeg",
        BannerUrl = "/images/captain_banner.jpeg",
        TrailerUrl = "https://www.youtube.com/embed/dKrVegVI0Us?si=KszQwQ7lRm3RX_sx&amp",
        Synopsis = "Political involvement in the Avengers' affairs causes a rift between Captain America and Iron Man.",
        Rating = 4.8,
        Reviews = new List<Review>() // Initialize the review list
            },
    };

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // ==========================================
        // PUBLIC SITE ACTIONS
        // ==========================================

        public IActionResult StoreFront(string searchString, string genre)
        {
            var movies = _movieLibrary.Where(m => m.ReleaseStatus != "Archived");

            if (!string.IsNullOrEmpty(searchString))
            {
                movies = movies.Where(s => s.Title.Contains(searchString, StringComparison.OrdinalIgnoreCase));
                ViewData["CurrentFilter"] = searchString;
            }

            if (!string.IsNullOrEmpty(genre))
            {
                movies = movies.Where(s => s.Genre.Contains(genre, StringComparison.OrdinalIgnoreCase));
                ViewData["CurrentGenre"] = genre;
            }

            ViewBag.Genres = _movieLibrary.Select(m => m.Genre).Distinct().ToList();
            return View(movies.ToList());
        }

        public IActionResult Details(int id)
        {
            var movie = _movieLibrary.FirstOrDefault(m => m.Id == id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        // 9. NEW: PROCESS REVIEW SUBMISSION
        [HttpPost]
        public IActionResult AddReview(int movieId, string userName, string comment, int starRating)
        {
            var movie = _movieLibrary.FirstOrDefault(m => m.Id == movieId);
            if (movie != null)
            {
                // If reviews list is null for some reason, initialize it
                if (movie.Reviews == null) movie.Reviews = new List<Review>();

                movie.Reviews.Add(new Review
                {
                    UserName = userName,
                    Comment = comment,
                    StarRating = starRating,
                    DatePosted = DateTime.Now
                });
            }

            // Send the user back to the details page of that movie to see their review
            return RedirectToAction("Details", new { id = movieId });
        }

        // ==========================================
        // ADMIN / MANAGEMENT ACTIONS
        // ==========================================

        public IActionResult Index()
        {
            return View(_movieLibrary);
        }

        [HttpGet]
        public IActionResult AddMovie()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddMovie(Movie newMovie)
        {
            newMovie.Id = _movieLibrary.Any() ? _movieLibrary.Max(m => m.Id) + 1 : 1;
            // Ensure the reviews list is ready even for newly added movies
            newMovie.Reviews = new List<Review>();
            _movieLibrary.Add(newMovie);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult EditMovie(int id)
        {
            var movie = _movieLibrary.FirstOrDefault(m => m.Id == id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        [HttpPost]
        public IActionResult EditMovie(Movie updatedMovie)
        {
            var index = _movieLibrary.FindIndex(m => m.Id == updatedMovie.Id);
            if (index != -1)
            {
                // Preserve the reviews so they don't get erased when editing movie info
                updatedMovie.Reviews = _movieLibrary[index].Reviews;
                _movieLibrary[index] = updatedMovie;
            }
            return RedirectToAction("Index");
        }

        public IActionResult ArchiveMovie(int id)
        {
            var movie = _movieLibrary.FirstOrDefault(m => m.Id == id);
            if (movie != null)
            {
                _movieLibrary.Remove(movie);
            }
            return RedirectToAction("Index");
        }

        // ==========================================
        // SYSTEM ACTIONS
        // ==========================================

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}