namespace ButtaLoveMVC.ViewModels
{
    public class ShoppingCartViewModel
    {
        public List<CartItemObj> CartItems { get; set; } = [];
        public class CartItemObj//nested class specifically for js
        {
            public int Id { get; set; }
            public int ProductId { get; set; }
            public double Weight { get; set; }
            public int Quantity { get; set; } = 1;
            public decimal Price { get; set; }
            public bool IsActive { get; set; } = false;
        }
        //You can still keep your display-only properties here
        //public decimal GrandTotal => CartItems.Sum(i => i.Price * i.Quantity);
    }
}
