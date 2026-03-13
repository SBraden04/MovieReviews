using DotNetMovieReviews.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovieReviews.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DotNetMovieReviews.Controllers
{
   //[Authorize(Roles = "Admin")]
    public class MoviesController : Controller
    {
        private readonly DotNetMovieReviewsContext _context;
        private readonly IBlobService _blobService;

        public MoviesController(IBlobService blobService, DotNetMovieReviewsContext context)
        {
            _blobService = blobService;
            _context = context;
        }

        // GET: Movies
        public async Task<IActionResult> Index(string? search)
        {
            var movies = _context.Movie.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                movies = movies.Where(m => m.Title.Contains(search));

            ViewData["Search"] = search;
            return View(await movies.ToListAsync());
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movie
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }

            var publishedReviews = await _context.Review
                .Where(r => r.MovieId == id && r.IsPublished)
                .Join(_context.Users,
                    r => r.UserId,
                    u => u.Id,
                    (r, u) => new ReviewViewModel
                    {
                        Rating = r.Rating,
                        ReviewText = r.ReviewText,
                        CreatedAt = r.CreatedAt,
                        UserName = u.UserName ?? u.Email ?? "Unknown"
                    })
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            ViewData["PublishedReviewCount"] = publishedReviews.Count;
            ViewData["PublishedReviews"] = publishedReviews;

            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Movies/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Synopsis,Genres,Rating,Runtime,ReleaseDate")] Movie movie, IFormFile posterImage)
        {
            if (ModelState.IsValid)
            {
                if (posterImage != null)
                {
                    movie.PosterImagePath = await _blobService.UploadFileAsync(posterImage, "container1");
                }
                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(movie);
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movie.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            return View(movie);
        }

        // POST: Movies/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Synopsis,Genres,Rating,Runtime,ReleaseDate")] Movie movie, IFormFile posterImage)
        {
            if (id != movie.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingMovie = await _context.Movie.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
                    if (existingMovie == null)
                        return NotFound();

                    if (posterImage != null)
                    {
                        movie.PosterImagePath = await _blobService.UploadFileAsync(posterImage, "container1");
                    }
                    else
                    {
                        movie.PosterImagePath = existingMovie.PosterImagePath;
                    }

                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(movie.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(movie);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movie
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movie.FindAsync(id);
            if (movie != null)
            {
                _context.Movie.Remove(movie);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovieExists(int id)
        {
            return _context.Movie.Any(e => e.Id == id);
        }
    }
}
