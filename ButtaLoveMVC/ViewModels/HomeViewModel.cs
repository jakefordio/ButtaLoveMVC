using ButtaLoveMVC.Models;

namespace ButtaLoveMVC.ViewModels
{
    public class HomeViewModel
    {
        public List<ContentBlock> Slides { get; set; } = [];
        public required string CurrentSeason { get; set; }
        public List<Product> Populars { get; set; } = [];
        public List<Product> Seasonals { get; set; } = [];
    }
}
