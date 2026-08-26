using System.ComponentModel.DataAnnotations;

namespace ButtaLoveMVC.Models
{
    public class NewsletterSubscription
    {
        [Key]
        public int Id { get; set; }
        [EmailAddress]
        public required string Email { get; set; }
        public DateTime SubscribedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}
