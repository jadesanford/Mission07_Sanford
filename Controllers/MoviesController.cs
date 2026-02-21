using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mission7Assignment.Data;
using Mission7Assignment.Models;

namespace Mission7Assignment.Controllers
{
    // Manages movie CRUD operations
    public class MoviesController : Controller
    {
        private readonly AppDbContext _context;

        public MoviesController(AppDbContext context)
        {
            _context = context;
        }

        // =======================
        // READ: Display all movies
        // =======================
        public IActionResult Index()
        {
            var movies = _context.Movies
                .Include(m => m.Category)
                .OrderBy(m => m.Title)
                .ToList();

            return View(movies);
        }

        // =======================
        // CREATE: Show movie form
        // =======================
        public IActionResult Create()
        {
            LoadCategories();
            return View();
        }

        // =======================
        // CREATE: Save new movie
        // =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Movie movie)
        {
            if (ModelState.IsValid)
            {
                _context.Movies.Add(movie);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            // Reload dropdown if validation fails
            LoadCategories();
            return View(movie);
        }

        // =======================
        // UPDATE: Show edit form
        // =======================
        public IActionResult Edit(int id)
        {
            var movie = _context.Movies.Find(id);
            if (movie == null)
                return NotFound();

            LoadCategories(movie.CategoryId);
            return View(movie);
        }

        // =======================
        // UPDATE: Save edits
        // =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Movie movie)
        {
            if (ModelState.IsValid)
            {
                _context.Movies.Update(movie);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            LoadCategories(movie.CategoryId);
            return View(movie);
        }

        // =======================
        // DELETE: Confirm page
        // =======================
        public IActionResult Delete(int id)
        {
            var movie = _context.Movies
                .Include(m => m.Category)
                .FirstOrDefault(m => m.MovieId == id);

            if (movie == null)
                return NotFound();

            return View(movie);
        }

        // =======================
        // DELETE: Perform deletion
        // =======================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var movie = _context.Movies.Find(id);

            if (movie != null)
            {
                _context.Movies.Remove(movie);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }

        // =======================
        // Helper: Load category dropdown
        // =======================
        private void LoadCategories(int? selectedId = null)
        {
            ViewBag.Categories = new SelectList(
                _context.Categories.OrderBy(c => c.CategoryName),
                "CategoryId",
                "CategoryName",
                selectedId
            );
        }
    }
}