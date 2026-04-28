using System;
using System.Windows;
using kursovya.Models;

namespace kursovya.Views
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;
            string fullName = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();

            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Введите логин!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPassword.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Введите ФИО!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtFullName.Focus();
                return;
            }

            // Проверка на существующего пользователя
            if (LoginWindow.RegisteredUsers.Exists(u => u.Username == username))
            {
                MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtUsername.Focus();
                return;
            }

            // Создаем нового пользователя
            var newUser = new LoginWindow.RegisteredUser
            {
                Username = username,
                Password = password,
                FullName = fullName,
                Phone = phone,
                Email = email,
                Role = "Client",
                RegistrationDate = DateTime.Now
            };

            LoginWindow.RegisteredUsers.Add(newUser);

            // Сохраняем в файл
            var data = DataStorage.LoadData();
            data.Users = LoginWindow.RegisteredUsers;
            DataStorage.SaveData(data);

            MessageBox.Show($"Регистрация успешна!\n\nДобро пожаловать, {fullName}!\n\nТеперь вы можете войти в систему.",
                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            this.Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}