using System.ComponentModel.DataAnnotations;

namespace ButtaLoveMVC.Models
{
    public class SiteSetting
    {
        [Key]
        public string Key { get; set; } // e.g., "InstagramUrl", "ContactEmail", "FreeShippingOver"
        public string Value { get; set; }
    }
}
