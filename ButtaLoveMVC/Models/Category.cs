using System.ComponentModel.DataAnnotations;

namespace ButtaLoveMVC.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(100)]
        public required string Name { get; set; }
        public required CategoryType Type { get; set; }
        public ICollection<Product> Products { get; set; } = [];
        public ICollection<ContentBlock> ContentBlocks { get; set; } = [];
    }


    public enum CategoryType
    {
        Content = 1,
        Product = 2
    }
}
