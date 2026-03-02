using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MovieReviews.Models;

namespace DotNetMovieReviews.Data
{
    public class DotNetMovieReviewsContext : DbContext
    {
        public DotNetMovieReviewsContext (DbContextOptions<DotNetMovieReviewsContext> options)
            : base(options)
        {
        }

        public DbSet<MovieReviews.Models.Movie> Movie { get; set; } = default!;
    }
}
