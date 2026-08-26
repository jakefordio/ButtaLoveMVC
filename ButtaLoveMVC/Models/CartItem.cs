using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ButtaLoveMVC.Models
{
    public class CartItem
    {
        [Key]
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        public required int ProductId { get; set; }
        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; } = null!;
        public required int Quantity { get; set; }
        public required string AppUserId { get; set; }
        [ForeignKey(nameof(AppUserId))]
        public AppUser AppUser { get; set; } = null!;

        // --- Snapshotted Values ---
        public required decimal Price { get; set; }  // Price at the moment it was added
        public required double Weight { get; set; } // e.g., "8oz"
        public string? Fragrance { get; set; } 
    }
}
