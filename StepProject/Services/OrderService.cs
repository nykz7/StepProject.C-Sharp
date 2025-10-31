using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace StepProject.Services
{
    public class OrderService
    {
        private string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "orders.json");
        public List<Order> Orders { get; set; } = new();

        public OrderService()
        {
            LoadOrders();
        }

        private void LoadOrders()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                Orders = JsonSerializer.Deserialize<List<Order>>(json) ?? new List<Order>();
            }
        }

        public void SaveOrders()
        {
            string json = JsonSerializer.Serialize(Orders, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        public void CreateOrder(Users user, List<Product> products)
        {
            decimal total = products.Sum(p => p.Price);

            if (user.Balance < total)
            {
                Console.WriteLine("Insufficient balance ! ");
                return;
            }

            user.Balance -= (int)total;

            Order newOrder = new Order()
            {
                OrderId = Orders.Count + 1,
                UserId = user.UserId,
                Products = products,
                TotalAmount = total,
                CreatedAt = DateTime.Now
            };

            Orders.Add(newOrder);
            SaveOrders();



            Console.WriteLine($"Order #{newOrder.OrderId} created succesfully! Total: {total}$");

        }

        public void ShowUserOrders(int userId)
        {
            var userOrders = Orders.Where(o => o.UserId == userId).ToList();

            if (userOrders.Count == 0)
            {
                Console.WriteLine("No orders found for this user");
                return;
            }

            foreach (var order in userOrders)
            {
                Console.WriteLine($"Order #{order.OrderId} - Total: {order.TotalAmount}$ - {order.CreatedAt}");
                
                foreach (var product in order.Products)
                {
                    Console.WriteLine($"{product.Name} ({product.Price}$)");
                }
            }
        }
    }
}

