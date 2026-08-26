using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ButtaLoveMVC.Models
{
    public class WeightPrice
    {
        [Key]
        public int Id { get; set; }

        public required int ProductId { get; set; }
        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; } = null!;

        public required double Weight { get; set; } = 0.00;
        public string? WeightStr { get { return (Weight > 0.0) ? Weight.ToString("N2") + " oz" : null; } }

        [Column(TypeName = "decimal(18,2)")]
        public required decimal Price { get; set; }
        public string? PriceStr { get { return (Price > 0) ? (Price.ToString("N2")): null; } }

    }

}
