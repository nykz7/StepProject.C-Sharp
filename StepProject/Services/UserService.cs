using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace StepProject.Services
{
    internal class UserService
    {
        private string filePath = "users.json";
        public List<Users> Users { get; set; } = new();

        public UserService()
        {
            LoadUsers();
        }

        private void LoadUsers()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                Users = JsonSerializer.Deserialize<List<Users>>(json) ?? new List<Users>();
            }
        }

        public void SaveUsers()
        {
            string json = JsonSerializer.Serialize(Users, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        public void Register(string username, string email, string password)
        {
            if(Users.Any(u => u.UserName == username))
            {
                Console.WriteLine("Username already exists!");
                return;
            }

            Users.Add(new Users
            {
                UserId = Users.Count + 1,
                UserName = username,
                Email = email,
                Password = password,
                Role = "Customer",
                Balance = 500,
                CreatedAt = DateTime.Now,
                IsActive = true
            });
            SaveUsers();
            Console.WriteLine("Registration SUCCESSFUL!");
        }
        
        public Users? Login(string username, string password)
        {
            var user = Users.FirstOrDefault(u => u.UserName == username && u.Password == password);
            if(user == null)
            {
                Console.WriteLine("Invalid username or password!");
                return null;
            }
            Console.WriteLine($"Welcome back, {user.UserName}!");
            return user;
        }

        public Users GetUserById(int id)
        {
            return Users.FirstOrDefault(u => u.UserId == id);
        }
        public void ShowAllUsers()
        {
            foreach (var user in Users)
            {
                Console.WriteLine($"ID: {user.UserId}, Name: {user.UserName}, Email: {user.Email}, Balance: {user.Balance}");
            }
        }


    }
}
