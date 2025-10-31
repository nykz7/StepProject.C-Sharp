using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;



namespace StepProject.Services
{
    public class ProductService
    {
        private string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "products.json");

        public List<Product> Products { get; set; } = new();

        public ProductService()
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                Products = JsonSerializer.Deserialize<List<Product>>(json) ?? new List<Product>();
            }
        }

        public void SaveProducts()
        {
            string json = JsonSerializer.Serialize(Products, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }
        public void AddProduct(Product product)
        {
            product.ProductId = Products.Count + 1;
            Products.Add(product);
            SaveProducts();
        }   
        public void ShowAllProducts()
        {
            foreach (var product in Products)
            {
                Console.WriteLine($"ID: {product.ProductId}, Name: {product.Name}, Category: {product.Category}, Price: {product.Price}, Stock: {product.Stock}, Available: {product.IsAvailable}");
            }
        }
    }

}
