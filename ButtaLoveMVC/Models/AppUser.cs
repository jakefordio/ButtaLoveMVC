using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ButtaLoveMVC.Models
{
    public class AppUser : IdentityUser
    {
        public required int BirthMonth { get; set; }
        public required int BirthDay { get; set; }

        [MaxLength(40)]
        public string? FirstName { get; set; }
        [MaxLength(40)]
        public string? LastName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public ICollection<Order> Orders { get; set; } = [];
        public ICollection<AppPage> AuthoredPages { get; set; } = [];
        public ICollection<ContentBlock> AuthoredBlocks { get; set; } = [];
    }
}