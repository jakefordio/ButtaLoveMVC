using System.ComponentModel.DataAnnotations;

namespace ButtaLoveMVC.Models
{
    public class AppPage
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(200)]
        public required string Title { get; set; }
        [MaxLength(200)]
        public required string Slug { get; set; }
        public bool IsPublished { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public required string AuthorId { get; set; }
        public AppUser Author { get; set; } = null!;
        [MaxLength(160)]
        public string? MetaDescription { get; set; }
        public string? MetaKeywords { get; set; }
        public ICollection<ContentBlock> ContentBlocks { get; set; } = [];
    }
}