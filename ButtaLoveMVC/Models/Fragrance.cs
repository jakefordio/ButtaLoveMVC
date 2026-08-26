using System.ComponentModel.DataAnnotations;

namespace ButtaLoveMVC.Models
{
    public class Fragrance
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(100)]
        public required string Name { get; set; }
        public string? Season { get; set; } //if there is a particular season associated
        public ICollection<Product> Products { get; set; } = [];
    }
}
