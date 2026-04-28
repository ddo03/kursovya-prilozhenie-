using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using kursovya.Models;

namespace kursovya.Views
{
    public partial class LoginWindow : Window
    {
        public static string CurrentUserName = "";
        public static string CurrentUserRole = "Client";

        public static List<RegisteredUser> RegisteredUsers = new List<RegisteredUser>();

        public class RegisteredUser
        {
            public string Username { get; set; }
            public string Password { get; set; }
            public string FullName { get; set; }
            public string Phone { get; set; }
            public string Email { get; set; }
            public string Role { get; set; } = "Client";
            public DateTime RegistrationDate { get; set; } = DateTime.Now;
        }

        public LoginWindow()
        {
            InitializeComponent();
            LoadUsersFromStorage();
        }

        private void LoadUsersFromStorage()
        {
            var data = DataStorage.LoadData();

            if (data.Users.Count > 0)
            {
                RegisteredUsers = data.Users;
            }
            else
            {
                // Тестовые пользователи
                RegisteredUsers = new List<RegisteredUser>
                {
                    new RegisteredUser { Username = "client", Password = "123", FullName = "Иван Петров", Role = "Client", RegistrationDate = DateTime.Now },
                    new RegisteredUser { Username = "admin", Password = "admin", FullName = "Администратор", Role = "Admin", RegistrationDate = DateTime.Now }
                };
                SaveUsersToStorage();
            }
        }

        private void SaveUsersToStorage()
        {
            var data = DataStorage.LoadData();
            data.Users = RegisteredUsers;
            DataStorage.SaveData(data);
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Password;

            var user = RegisteredUsers.Find(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                CurrentUserName = user.FullName;
                CurrentUserRole = user.Role;

                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            else
            {
                var existingUser = RegisteredUsers.Find(u => u.Username == username);
                if (existingUser != null)
                    MessageBox.Show("Неверный пароль! Попробуйте еще раз.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                else
                    MessageBox.Show("Пользователь не найден! Пожалуйста, зарегистрируйтесь.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow registerWindow = new RegisterWindow();
            registerWindow.Owner = this;
            registerWindow.ShowDialog();
        }

        private void ButtonClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}