using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ButtaLoveMVC.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(200)]
        public required string Name { get; set; }
        public required string Directions { get; set; }
        public required string Ingredients { get; set; }
        public required string Disclaimer { get; set; }
        public string? Season { get; set; }
        public string? Description { get; set; }
        [MaxLength(200)]
        public required string Slug { get; set; } // e.g., "lavender-body-butta"

        [MaxLength(160)]
        public string? MetaDescription { get; set; } // For Google search results

        public bool IsDiscontinued { get; set; } = false;
        public bool HideIfOutOfStock { get; set; } = false;

        public int StockQuantity { get; set; }
        public required int CategoryId { get; set; }
        [ForeignKey(nameof(CategoryId))]
        public Category Category { get; set; } = null!;
        public int? FragranceId { get; set; }
        [ForeignKey(nameof(FragranceId))]
        public Fragrance Fragrance { get; set; } = null!;
        public ICollection<ProductImage> Images { get; set; } = [];

        // List of order items with this product on the order
        public ICollection<OrderItem> OrderItems { get; set; } = [];
        // List of available weights for this product, and their prices
        public ICollection<WeightPrice> WeightPrices { get; set; } = [];
        [NotMapped]
        public List<WeightPrice> SortedWeights => WeightPrices.OrderBy(w => w.Price).ToList();
    }
}
