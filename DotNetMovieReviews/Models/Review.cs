using System.ComponentModel.DataAnnotations;

namespace MovieReviews.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public Movie? Movie { get; set; }
        public string UserId { get; set; } = string.Empty;

        [Required]
        [Range(0, 5)]
        [Display(Name = "Rating (0–5)")]
        public int Rating { get; set; }

        [Required]
        [MaxLength(1000)]
        [Display(Name = "Review")]
        public string ReviewText { get; set; } = string.Empty;

        public bool IsPublished { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
