using Microsoft.AspNetCore.Mvc;
using ProductInfo.Models;

namespace ProductInfo.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {

            List<Products> products = new List<Products>
            {
                new Products {ID = 1, Name = "Dell XPS 15", Description="High-performance laptop for creative professionals", Price = 1500, stock = 15},
                new Products {ID = 2, Name = "Apple MacBook Air", Description="Ultra-thin and light laptop with M2 chip", Price = 1100, stock = 25},
                new Products {ID = 3, Name = "Samsung Galaxy S23 Ultra", Description="Premium smartphone with advanced camera and S Pen", Price = 1200, stock = 30},
                new Products {ID = 4, Name = "Sony PlayStation 5", Description="Next-generation gaming console with ultra-fast SSD", Price = 500, stock = 5},
                new Products {ID = 5, Name = "Canon EOS R50", Description="Mirrorless camera with 4K video capabilities", Price = 800, stock = 12},
                new Products {ID = 6, Name = "Ninja Foodi 12-in-1", Description="Multi-cooker and air fryer with smart lid", Price = 250, stock = 20},
                new Products {ID = 7, Name = "Dyson V15 Detect", Description="Cordless vacuum cleaner with laser dust detection", Price = 700, stock = 8},
                new Products {ID = 8, Name = "Keurig K-Classic Coffee Maker", Description="Single-serve coffee brewer", Price = 80, stock = 50},
                new Products {ID = 9, Name = "Instant Pot Duo 7-in-1", Description="Electric pressure cooker, slow cooker, and more", Price = 100, stock = 40}
                //new Products {ID = 10, Name = "Le Creuset Dutch Oven", Description="Enamel cast iron pot", Price = 350, stock = 7},
                //new Products {ID = 11, Name = "Levi's 501 Original Jeans", Description="Classic straight-fit denim jeans", Price = 70, stock = 60},
                //new Products {ID = 12, Name = "Nike Air Force 1", Description="Iconic low-top sneakers", Price = 110, stock = 35},
                //new Products {ID = 13, Name = "Adidas Ultraboost 22", Description="Running shoes with responsive cushioning", Price = 190, stock = 18},
                //new Products {ID = 14, Name = "Ray-Ban Aviator Sunglasses", Description="Timeless pilot-style sunglasses", Price = 160, stock = 22},
                //new Products {ID = 15, Name = "The North Face Nuptse Jacket", Description="Puffer jacket with 700-fill goose down", Price = 280, stock = 10},
                //new Products {ID = 16, Name = "Fitbit Charge 5", Description="Advanced fitness and health tracker", Price = 150, stock = 28},
                //new Products {ID = 17, Name = "Philips Sonicare 4100", Description="Electric toothbrush for a deep clean", Price = 50, stock = 55},
                //new Products {ID = 18, Name = "Theragun Mini", Description="Portable massage gun for muscle relief", Price = 200, stock = 14},
                //new Products {ID = 19, Name = "Apple Watch Series 8", Description="Smartwatch with advanced health sensors", Price = 400, stock = 20},
                //new Products {ID = 20, Name = "Gatorade Gx Bottle", Description="Smart squeeze bottle with custom pods", Price = 15, stock = 75}
            };

            return View(products);
        }

        [Route("/Admin/Product/List")]
        public IActionResult ProductList()
        {
            List<Products> products = new List<Products>
            {
                new Products {ID = 1, Name = "Dell XPS 15", Description="High-performance laptop for creative professionals", Price = 1500, stock = 15},
                new Products {ID = 2, Name = "Apple MacBook Air", Description="Ultra-thin and light laptop with M2 chip", Price = 1100, stock = 25},
                new Products {ID = 3, Name = "Samsung Galaxy S23 Ultra", Description="Premium smartphone with advanced camera and S Pen", Price = 1200, stock = 30},
                new Products {ID = 4, Name = "Sony PlayStation 5", Description="Next-generation gaming console with ultra-fast SSD", Price = 500, stock = 5},
                new Products {ID = 5, Name = "Canon EOS R50", Description="Mirrorless camera with 4K video capabilities", Price = 800, stock = 12},
                new Products {ID = 6, Name = "Ninja Foodi 12-in-1", Description="Multi-cooker and air fryer with smart lid", Price = 250, stock = 20},
                new Products {ID = 7, Name = "Dyson V15 Detect", Description="Cordless vacuum cleaner with laser dust detection", Price = 700, stock = 8},
                new Products {ID = 8, Name = "Keurig K-Classic Coffee Maker", Description="Single-serve coffee brewer", Price = 80, stock = 50},
                new Products {ID = 9, Name = "Instant Pot Duo 7-in-1", Description="Electric pressure cooker, slow cooker, and more", Price = 100, stock = 40}
                //new Products {ID = 10, Name = "Le Creuset Dutch Oven", Description="Enamel cast iron pot", Price = 350, stock = 7},
                //new Products {ID = 11, Name = "Levi's 501 Original Jeans", Description="Classic straight-fit denim jeans", Price = 70, stock = 60},
                //new Products {ID = 12, Name = "Nike Air Force 1", Description="Iconic low-top sneakers", Price = 110, stock = 35},
                //new Products {ID = 13, Name = "Adidas Ultraboost 22", Description="Running shoes with responsive cushioning", Price = 190, stock = 18},
                //new Products {ID = 14, Name = "Ray-Ban Aviator Sunglasses", Description="Timeless pilot-style sunglasses", Price = 160, stock = 22},
                //new Products {ID = 15, Name = "The North Face Nuptse Jacket", Description="Puffer jacket with 700-fill goose down", Price = 280, stock = 10},
                //new Products {ID = 16, Name = "Fitbit Charge 5", Description="Advanced fitness and health tracker", Price = 150, stock = 28},
                //new Products {ID = 17, Name = "Philips Sonicare 4100", Description="Electric toothbrush for a deep clean", Price = 50, stock = 55},
                //new Products {ID = 18, Name = "Theragun Mini", Description="Portable massage gun for muscle relief", Price = 200, stock = 14},
                //new Products {ID = 19, Name = "Apple Watch Series 8", Description="Smartwatch with advanced health sensors", Price = 400, stock = 20},
                //new Products {ID = 20, Name = "Gatorade Gx Bottle", Description="Smart squeeze bottle with custom pods", Price = 15, stock = 75}
            };

            return View(products);
        }
    }
}
