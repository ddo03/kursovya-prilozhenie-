using System.Collections.Generic;
using System.Linq;
using kursovya.Models;

namespace kursovya.Services
{
    public static class AuthService
    {
        private static List<User> _users = new List<User>
        {
            new User { Id = 1, Username = "client", Password = "123", FullName = "Иван Петров", Phone = "+7(999)123-45-67", Email = "client@mail.ru", Role = "Client", RegistrationDate = System.DateTime.Now },
            new User { Id = 2, Username = "admin", Password = "admin", FullName = "Анна Смирнова", Phone = "+7(999)765-43-21", Email = "admin@mail.ru", Role = "Admin", RegistrationDate = System.DateTime.Now }
        };

        public static User CurrentUser { get; private set; }

        public static bool Login(string username, string password)
        {
            var user = _users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user != null)
            {
                CurrentUser = user;
                return true;
            }
            return false;
        }

        public static void Logout()
        {
            CurrentUser = null;
        }

        public static bool Register(User newUser)
        {
            if (_users.Any(u => u.Username == newUser.Username))
                return false;

            newUser.Id = _users.Count + 1;
            newUser.RegistrationDate = System.DateTime.Now;
            _users.Add(newUser);
            return true;
        }

        public static List<User> GetAllUsers()
        {
            return _users.Where(u => u.Role == "Client").ToList();
        }
    }
}