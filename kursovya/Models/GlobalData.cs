using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace kursovya.Models
{
    public static class GlobalData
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
            public string Status { get; set; } // "Active" или "Completed"
        }

        public static List<BikeItem> Bikes { get; private set; } = new List<BikeItem>();
        public static List<ReviewItem> Reviews { get; private set; } = new List<ReviewItem>();
        public static List<RentalItem> Rentals { get; private set; } = new List<RentalItem>();

        static GlobalData()
        {
            LoadBikes();
            LoadReviews();
            LoadRentals();
        }

        // ==================== РАБОТА С ВЕЛОСИПЕДАМИ ====================

        public static void LoadBikes()
        {
            try
            {
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bikes.json");
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    Bikes = JsonSerializer.Deserialize<List<BikeItem>>(json) ?? new List<BikeItem>();
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки велосипедов: {ex.Message}");
            }

            if (Bikes.Count == 0)
            {
                InitializeTestBikes();
                SaveBikes();
            }
        }

        public static void SaveBikes()
        {
            try
            {
                string json = JsonSerializer.Serialize(Bikes, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bikes.json"), json);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка сохранения велосипедов: {ex.Message}");
            }
        }

        // ==================== РАБОТА С ОТЗЫВАМИ ====================

        public static void LoadReviews()
        {
            try
            {
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "reviews.json");
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    Reviews = JsonSerializer.Deserialize<List<ReviewItem>>(json) ?? new List<ReviewItem>();
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки отзывов: {ex.Message}");
            }

            if (Reviews.Count == 0)
            {
                InitializeTestReviews();
                SaveReviews();
            }
        }

        public static void SaveReviews()
        {
            try
            {
                string json = JsonSerializer.Serialize(Reviews, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "reviews.json"), json);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка сохранения отзывов: {ex.Message}");
            }
        }

        public static void AddReview(ReviewItem review)
        {
            review.Id = Reviews.Count > 0 ? Reviews.Max(r => r.Id) + 1 : 1;
            Reviews.Add(review);
            SaveReviews();
        }

        public static List<ReviewItem> GetReviewsByBikeId(int bikeId)
        {
            return Reviews.Where(r => r.BikeId == bikeId).ToList();
        }

        public static List<ReviewItem> GetReviewsByUserName(string userName)
        {
            return Reviews.Where(r => r.UserName == userName).ToList();
        }

        // ==================== РАБОТА С АРЕНДАМИ ====================

        public static void LoadRentals()
        {
            try
            {
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "rentals.json");
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    Rentals = JsonSerializer.Deserialize<List<RentalItem>>(json) ?? new List<RentalItem>();
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки аренд: {ex.Message}");
            }

            if (Rentals.Count == 0)
            {
                InitializeTestRentals();
                SaveRentals();
            }
        }

        public static void SaveRentals()
        {
            try
            {
                string json = JsonSerializer.Serialize(Rentals, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "rentals.json"), json);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка сохранения аренд: {ex.Message}");
            }
        }

        public static void AddRental(RentalItem rental)
        {
            rental.Id = Rentals.Count > 0 ? Rentals.Max(r => r.Id) + 1 : 1;
            Rentals.Add(rental);
            SaveRentals();
        }

        public static void UpdateRental(RentalItem rental)
        {
            var index = Rentals.FindIndex(r => r.Id == rental.Id);
            if (index >= 0)
            {
                Rentals[index] = rental;
                SaveRentals();
            }
        }

        public static List<RentalItem> GetRentalsByUserId(int userId)
        {
            return Rentals.Where(r => r.UserId == userId).ToList();
        }

        public static List<RentalItem> GetRentalsByUserName(string userName)
        {
            return Rentals.Where(r => r.UserName == userName).ToList();
        }

        public static List<RentalItem> GetActiveRentals()
        {
            return Rentals.Where(r => r.Status == "Active").ToList();
        }

        // ==================== ТЕСТОВЫЕ ДАННЫЕ ====================

        private static void InitializeTestBikes()
        {
            Bikes = new List<BikeItem>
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

        private static void InitializeTestReviews()
        {
            Reviews = new List<ReviewItem>
            {
                new ReviewItem { Id = 1, UserName = "Александр", BikeId = 1, BikeName = "Stels Navigator 700", Date = DateTime.Now.AddDays(-5), Rating = 5, Comment = "Отличный велосипед для прогулок по паркам! Рама крепкая, передачи переключаются плавно." },
                new ReviewItem { Id = 2, UserName = "Елена", BikeId = 2, BikeName = "Forward Sport 2025", Date = DateTime.Now.AddDays(-3), Rating = 4, Comment = "Хороший спортивный велосипед. Легкий, быстрый." },
                new ReviewItem { Id = 3, UserName = "Мария", BikeId = 3, BikeName = "City Comfort", Date = DateTime.Now.AddDays(-2), Rating = 5, Comment = "Очень удобный велосипед. Седло мягкое, посадка прямая." },
                new ReviewItem { Id = 4, UserName = "Андрей", BikeId = 4, BikeName = "GT Avalanche Expert", Date = DateTime.Now.AddDays(-1), Rating = 5, Comment = "Профессиональный велосипед. Амортизация отличная." }
            };
        }

        private static void InitializeTestRentals()
        {
            Rentals = new List<RentalItem>
            {
                new RentalItem { Id = 1, UserId = 1, UserName = "Александр Смирнов", BikeId = 1, BikeName = "Stels Navigator 700", StartTime = DateTime.Now.AddDays(-3), EndTime = DateTime.Now.AddDays(-2), TotalCost = 1400, Status = "Completed" },
                new RentalItem { Id = 2, UserId = 2, UserName = "Елена Морозова", BikeId = 2, BikeName = "Forward Sport 2025", StartTime = DateTime.Now.AddDays(-1), EndTime = DateTime.Now.AddHours(-1), TotalCost = 800, Status = "Completed" },
                new RentalItem { Id = 3, UserId = 3, UserName = "Дмитрий Волков", BikeId = 3, BikeName = "City Comfort", StartTime = DateTime.Now.AddHours(-5), EndTime = DateTime.Now.AddHours(3), TotalCost = 750, Status = "Active" }
            };
        }
    }
}