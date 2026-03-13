using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MovieReviews.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DotNetMovieReviews.Data
{
    public class DotNetMovieReviewsContext : IdentityDbContext<IdentityUser, IdentityRole, string>
    {
        public DotNetMovieReviewsContext (DbContextOptions<DotNetMovieReviewsContext> options)
            : base(options)
        {
        }

        public DbSet<MovieReviews.Models.Movie> Movie { get; set; } = default!;
        public DbSet<MovieReviews.Models.Review> Review { get; set; } = default!;
    }
}
