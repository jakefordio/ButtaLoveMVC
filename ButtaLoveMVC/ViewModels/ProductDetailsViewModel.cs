using ButtaLoveMVC.Models;

namespace ButtaLoveMVC.ViewModels
{
    public class ProductDetailsViewModel
    {
        public string AppUserId { get; set; } = string.Empty; //in case current user adds this product to shopping cart
        public required Product Product { get; set; }
        public bool IsBestSeller { get; set; } = false;
        public List<Product> Seasonals { get; set; } = [];
        public List<Product> Populars { get; set; } = [];
    }
}
