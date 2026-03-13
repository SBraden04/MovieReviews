using DotNetMovieReviews.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieReviews.Models;

namespace DotNetMovieReviews.Controllers
{
    [Authorize]
    public class ReviewsController : Controller
    {
        private readonly DotNetMovieReviewsContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ReviewsController(DotNetMovieReviewsContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Reviews/Index?movieId=5
        public async Task<IActionResult> Index(int movieId)
        {
            var movie = await _context.Movie.FindAsync(movieId);
            if (movie == null)
                return NotFound();

            var userId = _userManager.GetUserId(User);
            var reviews = await _context.Review
                .Where(r => r.MovieId == movieId && r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            ViewBag.Movie = movie;
            return View(reviews);
        }

        // GET: Reviews/Create?movieId=5
        public async Task<IActionResult> Create(int movieId)
        {
            var movie = await _context.Movie.FindAsync(movieId);
            if (movie == null)
                return NotFound();

            var userId = _userManager.GetUserId(User);
            var existing = await _context.Review
                .FirstOrDefaultAsync(r => r.MovieId == movieId && r.UserId == userId);

            if (existing != null)
                return RedirectToAction(nameof(Index), new { movieId });

            ViewBag.Movie = movie;
            return View();
        }

        // POST: Reviews/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MovieId,Rating,ReviewText")] Review review)
        {
            var userId = _userManager.GetUserId(User)!;

            var existing = await _context.Review
                .FirstOrDefaultAsync(r => r.MovieId == review.MovieId && r.UserId == userId);

            if (existing != null)
                return RedirectToAction(nameof(Index), new { movieId = review.MovieId });

            if (ModelState.IsValid)
            {
                review.UserId = userId;
                review.IsPublished = false;
                review.CreatedAt = DateTime.UtcNow;
                _context.Add(review);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { movieId = review.MovieId });
            }

            ViewBag.Movie = await _context.Movie.FindAsync(review.MovieId);
            return View(review);
        }

        // GET: Reviews/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var review = await _context.Review.FindAsync(id);
            if (review == null)
                return NotFound();

            var userId = _userManager.GetUserId(User);
            if (review.UserId != userId || review.IsPublished)
                return Forbid();

            ViewBag.Movie = await _context.Movie.FindAsync(review.MovieId);
            return View(review);
        }

        // POST: Reviews/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,MovieId,Rating,ReviewText")] Review review)
        {
            if (id != review.Id)
                return NotFound();

            var existing = await _context.Review.FindAsync(id);
            if (existing == null)
                return NotFound();

            var userId = _userManager.GetUserId(User);
            if (existing.UserId != userId || existing.IsPublished)
                return Forbid();

            if (ModelState.IsValid)
            {
                existing.Rating = review.Rating;
                existing.ReviewText = review.ReviewText;
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { movieId = existing.MovieId });
            }

            ViewBag.Movie = await _context.Movie.FindAsync(existing.MovieId);
            return View(review);
        }

        // GET: Reviews/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var review = await _context.Review
                .Include(r => r.Movie)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (review == null)
                return NotFound();

            var userId = _userManager.GetUserId(User);
            if (review.UserId != userId || review.IsPublished)
                return Forbid();

            return View(review);
        }

        // POST: Reviews/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var review = await _context.Review.FindAsync(id);
            if (review == null)
                return NotFound();

            var userId = _userManager.GetUserId(User);
            if (review.UserId != userId || review.IsPublished)
                return Forbid();

            var movieId = review.MovieId;
            _context.Review.Remove(review);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { movieId });
        }

        // POST: Reviews/Publish/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Publish(int id)
        {
            var review = await _context.Review.FindAsync(id);
            if (review == null)
                return NotFound();

            var userId = _userManager.GetUserId(User);
            if (review.UserId != userId || review.IsPublished)
                return Forbid();

            var alreadyPublished = await _context.Review
                .AnyAsync(r => r.MovieId == review.MovieId && r.UserId == userId && r.IsPublished && r.Id != id);

            if (alreadyPublished)
                return RedirectToAction(nameof(Index), new { movieId = review.MovieId });

            review.IsPublished = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { movieId = review.MovieId });
        }
    }
}
