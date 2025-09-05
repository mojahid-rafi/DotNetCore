using Microsoft.AspNetCore.Mvc;
using ProductInfo.Models;
using System.Runtime.CompilerServices;

namespace ProductInfo.Components
{
    public class TopProductsViewComponent : ViewComponent
    {
        private static readonly List<Products> data = [

            new Products { ID = 1, Name = "Dell XPS 15", Description = "High-performance laptop for creative professionals", Price = 1500, stock = 15 },
            new Products { ID = 2, Name = "Apple MacBook Air", Description = "Ultra-thin and light laptop with M2 chip", Price = 1100, stock = 25 },
            new Products { ID = 3, Name = "Samsung Galaxy S23 Ultra", Description = "Premium smartphone with advanced camera and S Pen", Price = 1200, stock = 30 },
            new Products { ID = 4, Name = "Sony PlayStation 5", Description = "Next-generation gaming console with ultra-fast SSD", Price = 500, stock = 5 },
            new Products { ID = 5, Name = "Canon EOS R50", Description = "Mirrorless camera with 4K video capabilities", Price = 800, stock = 12 },
            new Products { ID = 6, Name = "Ninja Foodi 12-in-1", Description = "Multi-cooker and air fryer with smart lid", Price = 250, stock = 20 },
            new Products { ID = 7, Name = "Dyson V15 Detect", Description = "Cordless vacuum cleaner with laser dust detection", Price = 700, stock = 8 },
            new Products { ID = 8, Name = "Keurig K-Classic Coffee Maker", Description = "Single-serve coffee brewer", Price = 80, stock = 50 },
            new Products { ID = 9, Name = "Instant Pot Duo 7-in-1", Description = "Electric pressure cooker, slow cooker, and more", Price = 100, stock = 40 }
        ];

        public IViewComponentResult Invoke(int count = 3)
        {
            var items = data.Take(count).ToList();
             
            return View();
        }
        
    }
}
