namespace MovieReviews.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string? PosterImagePath { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Synopsis { get; set; } = string.Empty;
        public string Genres { get; set; } = string.Empty;
        public double Rating { get; set; }
        public double Runtime { get; set; }
        public DateOnly ReleaseDate { get; set; } = new DateOnly();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
