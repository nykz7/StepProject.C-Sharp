using StepProject.Services;

namespace StepProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //    ProductService productService = new ProductService();

            //    Console.WriteLine("Current Products:");
            //    productService.ShowAllProducts();

            //    Console.WriteLine("\nAdd a new product?");
            //    Console.Write("Enter product name: ");
            //    string name = Console.ReadLine() ?? string.Empty;

            //    Console.Write("Category: ");
            //    string category = Console.ReadLine() ?? string.Empty;

            //    Console.Write("Price: ");
            //    decimal price = decimal.Parse(Console.ReadLine() ?? "0");

            //    Console.Write("Stock: ");
            //    int stock = int.Parse(Console.ReadLine() ?? "0");

            //    Product newProduct = new Product
            //    {
            //        Name = name,
            //        Category = category,
            //        Price = price,
            //        Stock = stock,
            //        IsAvailable = stock > 0
            //    };

            //    
            //    productService.AddProduct(newProduct);

            //    Console.WriteLine("\nNew product added successfully.");
            //    Console.WriteLine("\nUpdated list:");
            //    productService.ShowAllProducts();



            //    UserService userService = new UserService();

            //    Console.WriteLine("1. Register\n2. Login");
            //    int choice = int.Parse(Console.ReadLine() ?? "0");

            //    if (choice == 1)
            //    {
            //        Console.Write("Enter username: ");
            //        string username = Console.ReadLine();
            //        Console.Write("Enter email: ");
            //        string email = Console.ReadLine();
            //        Console.Write("Enter password: ");
            //        string password = Console.ReadLine();

            //        userService.Register(username, email, password);
            //    }
            //    else if (choice == 2)
            //    {
            //        Console.Write("username: ");
            //        string username = Console.ReadLine();
            //        Console.Write("password: ");
            //        string password = Console.ReadLine();

            //        OrderService orderService = new OrderService();

            //        // ვირჩევთ მომხმარებელს
            //        var user = userService.Login(username, password);
            //        if (user == null) return;

            //        // ვირჩევთ პროდუქტებს
            //        productService.ShowAllProducts();
            //        Console.WriteLine("Enter product ID to buy (comma separated): ");
            //        string[] ids = Console.ReadLine().Split(',');
            //        List<Product> selectedProducts = productService.Products
            //            .Where(p => ids.Select(int.Parse).Contains(p.ProductId))
            //            .ToList();

            //        // შეკვეთის შექმნა
            //        orderService.CreateOrder(user, selectedProducts);

            //        // შეკვეთების ჩვენება
            //        orderService.ShowUserOrders(user.UserId);
            //    }



            UserService userService = new UserService();
            ProductService productService = new ProductService();
            OrderService orderService = new OrderService();

            Users? currentUser = null;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("======== Welcome to StepProject Store ========");
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("0. Exit");
                Console.WriteLine("Select:");
                string choice = Console.ReadLine() ?? "0";

                if (choice == "1")
                {
                    Console.WriteLine("Enter username:");
                    string username = Console.ReadLine() ?? string.Empty;

                    Console.WriteLine("Enter email:");
                    string email = Console.ReadLine() ?? string.Empty;

                    Console.WriteLine("Enter password: ");
                    string password = Console.ReadLine() ?? string.Empty;

                    userService.Register(username, email, password);
                    Console.WriteLine("Registration complete! please log in");
                    Console.ReadKey();
                }
                else if (choice == "2")
                {
                    Console.WriteLine("Username: ");
                    string username = Console.ReadLine() ?? string.Empty;

                    Console.WriteLine("Password: ");
                    string password = Console.ReadLine() ?? string.Empty;

                    currentUser = userService.Login(username, password);

                    if (currentUser != null)
                    {
                        Console.WriteLine($"Welcome back {currentUser.UserName}");
                        Console.ReadKey();
                        UserMenu(currentUser, userService, productService, orderService);
                    }
                    else
                    {
                        Console.WriteLine("Login failed");
                        Console.ReadKey();
                    }
                }
                else if (choice == "0")
                {
                    Console.WriteLine("Goodbye!");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid choice");
                    Console.ReadKey();
                }
            }
        }

        static void UserMenu(Users user, UserService userService, ProductService productService, OrderService orderService)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=== User Menu ({user.UserName}) ===");
                Console.WriteLine($"Balance: {user.Balance}$");
                Console.WriteLine("1. View ALl Products");
                Console.WriteLine("2. Buy products");
                Console.WriteLine("3. View my orders");
                Console.WriteLine("4. Add new products");
                Console.WriteLine("0. Logout");
                Console.Write("Select:");
                string choice = Console.ReadLine() ?? "0";

                if (choice == "1")
                {
                    Console.WriteLine("--- Available Products --- ");
                    productService.ShowAllProducts();
                    Console.ReadKey();
                }
                else if (choice == "2")
                {
                    Console.WriteLine("--- Products ---");
                    productService.ShowAllProducts();

                    Console.WriteLine("Enter product IDs to buy:");
                    string[] ids = Console.ReadLine()?.Split(',') ?? Array.Empty<string>();

                    List<Product> selectedProducts = productService.Products
                        .Where(p => ids.Select(id => int.TryParse(id, out var pid) ? pid : -1)
                        .Contains(p.ProductId))
                        .ToList();

                    if (selectedProducts.Count == 0)
                    {
                        Console.WriteLine("No valid products selected");
                    }
                    else
                    {
                        orderService.CreateOrder(user, selectedProducts);
                        //userService.updateUserbalance(user.UserId, user.Balance);
                    }

                    Console.ReadKey();
                }
                else if (choice == "4")
                {
                    Console.Write("Enter product name:");
                    string name = Console.ReadLine() ?? string.Empty;

                    Console.Write("Category:");
                    string category = Console.ReadLine() ?? string.Empty;

                    Console.Write("Price:");
                    int price = int.Parse(Console.ReadLine() ?? "0");

                    Console.Write("Stock:");
                    int stock = int.Parse(Console.ReadLine() ??  "0");

                    Product newProduct = new Product
                    {
                        Name = name,
                        Category = category,
                        Price = price,
                        Stock = stock,
                        IsAvailable = stock > 0
                    };

                    productService.AddProduct(newProduct);
                    Console.WriteLine("Product added");
                    Console.ReadKey();
                }
                else if (choice == "0")
                {
                    Console.WriteLine("Logging out...");
                    Console.ReadKey();
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid choice! ");
                    Console.ReadKey();
                }
            }
        }
    }
  }


