using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace kursovya.Views
{
    public partial class AdminPanelPage : Page
    {
        // Класс для велосипеда
        public class BikeItem
        {
            public int Id { get; set; }
            public string Model { get; set; }
            public string Type { get; set; }
            public string Description { get; set; }
            public string Location { get; set; }
            public decimal PricePerHour { get; set; }
            public decimal PricePerDay { get; set; }
            public bool IsAvailable { get; set; }
        }

        // Класс для аренды
        public class RentalItem
        {
            public int Id { get; set; }
            public int UserId { get; set; }
            public string UserName { get; set; }
            public int BikeId { get; set; }
            public string BikeName { get; set; }
            public DateTime StartTime { get; set; }
            public DateTime EndTime { get; set; }
            public decimal TotalCost { get; set; }
            public string Status { get; set; }
        }

        // Класс для отзыва
        public class ReviewItem
        {
            public int Id { get; set; }
            public string UserName { get; set; }
            public int BikeId { get; set; }
            public string BikeName { get; set; }
            public DateTime Date { get; set; }
            public int Rating { get; set; }
            public string Comment { get; set; }
        }

        private List<BikeItem> allBikes;
        private List<RentalItem> allRentals;
        private List<ReviewItem> allReviews;

        // Статический список для хранения велосипедов между сессиями
        public static List<BikeItem> GlobalBikesList = new List<BikeItem>();

        public AdminPanelPage()
        {
            InitializeComponent();
            LoadBikesFromStorage();   // Загружаем велосипеды из файла
            LoadReviewsFromStorage(); // Загружаем отзывы из файла
            LoadRentalsTestData();    // Загружаем тестовые аренды
        }

        // ==================== РАБОТА С ФАЙЛОВЫМ ХРАНЕНИЕМ (ВЕЛОСИПЕДЫ) ====================

        private void SaveBikesToStorage()
        {
            try
            {
                string json = System.Text.Json.JsonSerializer.Serialize(GlobalBikesList, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                System.IO.File.WriteAllText(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bikes.json"), json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения велосипедов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadBikesFromStorage()
        {
            try
            {
                string filePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bikes.json");
                if (System.IO.File.Exists(filePath))
                {
                    string json = System.IO.File.ReadAllText(filePath);
                    GlobalBikesList = System.Text.Json.JsonSerializer.Deserialize<List<BikeItem>>(json) ?? new List<BikeItem>();
                }
                else
                {
                    InitializeTestBikes();
                    SaveBikesToStorage();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки велосипедов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                InitializeTestBikes();
            }
            allBikes = new List<BikeItem>(GlobalBikesList);
            BikesItemsControl.ItemsSource = allBikes;
        }

        private void InitializeTestBikes()
        {
            GlobalBikesList = new List<BikeItem>
            {
                new BikeItem { Id = 1, Model = "Stels Navigator 700", Type = "Горный", Description = "Надежный велосипед для прогулок по паркам.", Location = "Центральный парк", PricePerHour = 350, PricePerDay = 1400, IsAvailable = true },
                new BikeItem { Id = 2, Model = "Forward Sport 2025", Type = "Спортивный", Description = "Легкий и быстрый велосипед.", Location = "Набережная", PricePerHour = 400, PricePerDay = 1600, IsAvailable = true },
                new BikeItem { Id = 3, Model = "City Comfort", Type = "Городской", Description = "Комфортный прогулочный велосипед.", Location = "Центральный парк", PricePerHour = 250, PricePerDay = 1000, IsAvailable = true },
                new BikeItem { Id = 4, Model = "GT Avalanche Expert", Type = "Горный", Description = "Профессиональный горный велосипед.", Location = "Лесопарк", PricePerHour = 450, PricePerDay = 1800, IsAvailable = true },
                new BikeItem { Id = 5, Model = "Trek FX 3", Type = "Гибридный", Description = "Универсальный велосипед для города.", Location = "Парк Горького", PricePerHour = 380, PricePerDay = 1500, IsAvailable = true },
                new BikeItem { Id = 6, Model = "Giant Escape 3", Type = "Городской", Description = "Надежный городской велосипед.", Location = "ВДНХ", PricePerHour = 300, PricePerDay = 1200, IsAvailable = false },
                new BikeItem { Id = 7, Model = "Merida Big Nine", Type = "Горный", Description = "Крепкий горный велосипед.", Location = "Лесопарк", PricePerHour = 500, PricePerDay = 2000, IsAvailable = true },
                new BikeItem { Id = 8, Model = "Cube Aim Pro", Type = "Горный", Description = "Немецкое качество.", Location = "Битцевский лес", PricePerHour = 420, PricePerDay = 1700, IsAvailable = true },
                new BikeItem { Id = 9, Model = "Scott Sub Cross 10", Type = "Гибридный", Description = "Стильный городской велосипед.", Location = "Сокольники", PricePerHour = 360, PricePerDay = 1450, IsAvailable = true },
                new BikeItem { Id = 10, Model = "Author Aura 24", Type = "Женский", Description = "Специально для женщин.", Location = "Центральный парк", PricePerHour = 280, PricePerDay = 1100, IsAvailable = true },
                new BikeItem { Id = 11, Model = "Kona Dew Plus", Type = "Городской", Description = "Современный городской велосипед.", Location = "Набережная", PricePerHour = 320, PricePerDay = 1300, IsAvailable = true },
                new BikeItem { Id = 12, Model = "Specialized Rockhopper", Type = "Горный", Description = "Легендарная модель.", Location = "Лесопарк", PricePerHour = 480, PricePerDay = 1900, IsAvailable = false }
            };
        }

        // ==================== РАБОТА С ФАЙЛОВЫМ ХРАНЕНИЕМ (ОТЗЫВЫ) ====================

        private void SaveReviewsToStorage()
        {
            try
            {
                string json = System.Text.Json.JsonSerializer.Serialize(allReviews, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                System.IO.File.WriteAllText(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "reviews.json"), json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения отзывов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadReviewsFromStorage()
        {
            try
            {
                string filePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "reviews.json");
                if (System.IO.File.Exists(filePath))
                {
                    string json = System.IO.File.ReadAllText(filePath);
                    allReviews = System.Text.Json.JsonSerializer.Deserialize<List<ReviewItem>>(json) ?? new List<ReviewItem>();
                }
                else
                {
                    InitializeTestReviews();
                    SaveReviewsToStorage();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отзывов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                InitializeTestReviews();
            }
            AllReviewsItemsControl.ItemsSource = allReviews;
        }

        private void InitializeTestReviews()
        {
            allReviews = new List<ReviewItem>
            {
                new ReviewItem { Id = 1, UserName = "Александр Смирнов", BikeId = 1, BikeName = "Stels Navigator 700", Date = DateTime.Now.AddDays(-5), Rating = 5, Comment = "Отличный велосипед для прогулок по паркам! Рама крепкая, передачи переключаются плавно." },
                new ReviewItem { Id = 2, UserName = "Елена Морозова", BikeId = 2, BikeName = "Forward Sport 2025", Date = DateTime.Now.AddDays(-3), Rating = 4, Comment = "Хороший спортивный велосипед. Легкий, быстрый. Для городских дорог немного жестковат." },
                new ReviewItem { Id = 3, UserName = "Мария Сидорова", BikeId = 3, BikeName = "City Comfort", Date = DateTime.Now.AddDays(-2), Rating = 5, Comment = "Очень удобный велосипед. Седло мягкое, посадка прямая, спина не устает." },
                new ReviewItem { Id = 4, UserName = "Андрей Кузнецов", BikeId = 4, BikeName = "GT Avalanche Expert", Date = DateTime.Now.AddDays(-1), Rating = 5, Comment = "Профессиональный велосипед. Амортизация отличная, тормоза дисковые." },
                new ReviewItem { Id = 5, UserName = "Ольга Новикова", BikeId = 10, BikeName = "Author Aura 24", Date = DateTime.Now.AddDays(-2), Rating = 5, Comment = "Очень удобный женский велосипед. Рама низкая, садиться легко." },
                new ReviewItem { Id = 6, UserName = "Иван Петров", BikeId = 11, BikeName = "Kona Dew Plus", Date = DateTime.Now.AddDays(-1), Rating = 4, Comment = "Хороший городской велосипед. Устойчивый, руль удобный." }
            };
        }

        // ==================== ТЕСТОВЫЕ ДАННЫЕ АРЕНД ====================

        private void LoadRentalsTestData()
        {
            allRentals = new List<RentalItem>
            {
                new RentalItem { Id = 1, UserId = 1, UserName = "Александр Смирнов", BikeId = 1, BikeName = "Stels Navigator 700", StartTime = DateTime.Now.AddDays(-3), EndTime = DateTime.Now.AddDays(-2), TotalCost = 1400, Status = "Завершена" },
                new RentalItem { Id = 2, UserId = 2, UserName = "Елена Морозова", BikeId = 2, BikeName = "Forward Sport 2025", StartTime = DateTime.Now.AddDays(-1), EndTime = DateTime.Now.AddHours(-1), TotalCost = 800, Status = "Завершена" },
                new RentalItem { Id = 3, UserId = 3, UserName = "Дмитрий Волков", BikeId = 3, BikeName = "City Comfort", StartTime = DateTime.Now.AddHours(-5), EndTime = DateTime.Now.AddHours(3), TotalCost = 750, Status = "Активна" },
                new RentalItem { Id = 4, UserId = 1, UserName = "Александр Смирнов", BikeId = 4, BikeName = "GT Avalanche Expert", StartTime = DateTime.Now.AddHours(-2), EndTime = DateTime.Now.AddHours(4), TotalCost = 900, Status = "Активна" },
                new RentalItem { Id = 5, UserId = 2, UserName = "Елена Морозова", BikeId = 7, BikeName = "Merida Big Nine", StartTime = DateTime.Now.AddHours(-1), EndTime = DateTime.Now.AddHours(5), TotalCost = 1000, Status = "Активна" }
            };
            AllRentalsItemsControl.ItemsSource = allRentals;
        }

        // ==================== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ====================

        private void RefreshBikesList()
        {
            BikesItemsControl.ItemsSource = null;
            BikesItemsControl.ItemsSource = allBikes;
        }

        private void UpdateBikeListPage()
        {
            var mainWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();
            if (mainWindow != null && mainWindow.ContentFrame.Content is BikeListPage bikeListPage)
            {
                bikeListPage.RefreshBikesList();
            }
        }

        // ==================== ОБРАБОТЧИКИ КНОПОК ====================

        private void BtnAddBike_Click(object sender, RoutedEventArgs e)
        {
            BikeEditWindow editWindow = new BikeEditWindow();
            editWindow.Owner = Window.GetWindow(this);
            if (editWindow.ShowDialog() == true)
            {
                allBikes.Add(editWindow.EditingBike);
                GlobalBikesList.Add(editWindow.EditingBike);
                RefreshBikesList();
                UpdateBikeListPage();
                SaveBikesToStorage();
                MessageBox.Show($"Велосипед \"{editWindow.EditingBike.Model}\" успешно добавлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnEditBike_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            BikeItem bike = button.Tag as BikeItem;

            BikeEditWindow editWindow = new BikeEditWindow(bike);
            editWindow.Owner = Window.GetWindow(this);
            if (editWindow.ShowDialog() == true)
            {
                var index = GlobalBikesList.FindIndex(b => b.Id == bike.Id);
                if (index >= 0)
                {
                    GlobalBikesList[index] = bike;
                }
                RefreshBikesList();
                UpdateBikeListPage();
                SaveBikesToStorage();
                MessageBox.Show($"Велосипед \"{bike.Model}\" обновлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnDeleteBike_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            BikeItem bike = button.Tag as BikeItem;

            MessageBoxResult result = MessageBox.Show($"Удалить велосипед \"{bike.Model}\"?\n\nЭто действие нельзя отменить.",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                allBikes.Remove(bike);
                GlobalBikesList.RemoveAll(b => b.Id == bike.Id);
                RefreshBikesList();
                UpdateBikeListPage();
                SaveBikesToStorage();
                MessageBox.Show($"Велосипед \"{bike.Model}\" удален из системы.",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}