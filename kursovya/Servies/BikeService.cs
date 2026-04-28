using System.Collections.Generic;
using System.Linq;
using kursovya.Models;

namespace kursovya.Services
{
    public static class BikeService
    {
        private static List<Bike> _bikes = new List<Bike>
        {
            new Bike { Id = 1, Model = "Stels Navigator", Type = "Городской", PricePerHour = 150, PricePerDay = 800, IsAvailable = true, Location = "Центральный парк", Description = "Удобный городской велосипед" },
            new Bike { Id = 2, Model = "Trek Marlin", Type = "Горный", PricePerHour = 200, PricePerDay = 1000, IsAvailable = true, Location = "Центральный парк", Description = "Для бездорожья" },
            new Bike { Id = 3, Model = "Xiaomi Qicycle", Type = "Электро", PricePerHour = 300, PricePerDay = 1500, IsAvailable = false, Location = "Набережная", Description = "Электрический" },
            new Bike { Id = 4, Model = "Giant Escape", Type = "Городской", PricePerHour = 120, PricePerDay = 600, IsAvailable = true, Location = "Набережная", Description = "Легкий и быстрый" },
            new Bike { Id = 5, Model = "Author Strada", Type = "Шоссейный", PricePerHour = 250, PricePerDay = 1200, IsAvailable = true, Location = "Лесопарк", Description = "Для скоростной езды" },
        };

        public static List<Bike> GetAllBikes()
        {
            return _bikes;
        }

        public static List<Bike> GetAvailableBikes()
        {
            return _bikes.Where(b => b.IsAvailable).ToList();
        }

        public static List<Bike> GetBikesByLocation(string location)
        {
            return _bikes.Where(b => b.Location == location && b.IsAvailable).ToList();
        }

        public static Bike GetBikeById(int id)
        {
            return _bikes.FirstOrDefault(b => b.Id == id);
        }

        public static void AddBike(Bike bike)
        {
            bike.Id = _bikes.Count + 1;
            _bikes.Add(bike);
        }

        public static void UpdateBike(Bike bike)
        {
            var index = _bikes.FindIndex(b => b.Id == bike.Id);
            if (index != -1)
                _bikes[index] = bike;
        }

        public static void DeleteBike(int id)
        {
            var bike = _bikes.FirstOrDefault(b => b.Id == id);
            if (bike != null)
                _bikes.Remove(bike);
        }

        public static List<string> GetAllLocations()
        {
            return _bikes.Select(b => b.Location).Distinct().ToList();
        }
    }
}