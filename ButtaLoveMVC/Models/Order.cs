using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ButtaLoveMVC.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        public required string AppUserId { get; set; }
        [ForeignKey("AppUserId")]
        public AppUser User { get; set; } = null!;
        [Column(TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Tax { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal ShippingCost { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }
        [MaxLength(255)]
        public string? StripePaymentIntentId { get; set; }
        [MaxLength(50)]
        public required string OrderStatus { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<OrderItem> OrderItems { get; set; } = [];
        #region Shipping Information
        public string? TrackingNumber { get; set; }
        public string? Carrier { get; set; } // e.g., "USPS", "UPS"
        public DateTime? ShippedAt { get; set; }

        [MaxLength(100)]
        public string? ShippingRecipient { get; set; } // Who it's going to
        [MaxLength(255)]
        public required string ShippingAddress { get; set; }
        [MaxLength(100)]
        public required string ShippingCity { get; set; }
        [MaxLength(50)]
        public required string ShippingState { get; set; }
        [MaxLength(20)]
        public required string ShippingZipCode { get; set; }
        #endregion

        #region Billing Information
        [MaxLength(50)]
        public string? PromoCodeUsed { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }
        #endregion
    }
}
