using System.ComponentModel.DataAnnotations;

namespace ButtaLoveMVC.Models
{
    public class ProductReview
    {
        [Key]
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string AppUserId { get; set; }
        [Range(1, 5)]
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
