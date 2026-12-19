using Microsoft.AspNetCore.Mvc;
using Shop.Models;

namespace Shop.Controllers
{
    public class ProductsController : Controller
    {
        private static List<Product> Products = new List<Product>
        {
            new Product
            {
                Id = 1 , Name =  "Laptop" , Price = 25000,Category = "Electronics",
                Description = "A powerful laptop for work and study"
            },
            new Product
            {
                Id = 2 , Name = "Headphones" , Price = 1500 , Category = "Electronics",
                Description = "High quality headphones with clear sound"
            },

            new Product
            {
                Id = 3 , Name = "Keyboard" , Price = 800 , Category = "Accessories",
                Description = "A comfortable keyboard for everyday use"
            },
            new Product
            {
                Id = 4 , Name = "Moues" , Price = 500 , Category = "Accessories",
                Description = "An optical mouse for smooth navigation"
            },

            new Product
            {
                Id = 5 , Name = "Printer" , Price = 7000 , Category = "Electronics" ,
                Description = "A printer for home and office use"
            },
        };
    


public IActionResult Index(string? search, string? category)
{
    var filteredProducts = Products.AsQueryable();

    if (!string.IsNullOrEmpty(search))
    {
        filteredProducts = filteredProducts
            .Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
    }

    if (!string.IsNullOrEmpty(category))
    {
        filteredProducts = filteredProducts
            .Where(p => p.Category == category);
    }

    return View(filteredProducts.ToList());
}

     
public IActionResult Details(int id)
{
    var product = Products.FirstOrDefault(p => p.Id == id);

    if (product == null)
    {
        return NotFound();
    }

    return View(product);
}   
}
}