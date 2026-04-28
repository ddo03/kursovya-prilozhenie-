using System;

namespace kursovya.Models
{
    public class Bike
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public string Type { get; set; } // "Городской", "Горный", "Электро", "Детский"
        public decimal PricePerHour { get; set; }
        public decimal PricePerDay { get; set; }
        public bool IsAvailable { get; set; }
        public string Location { get; set; } // Точка проката
        public string Description { get; set; }
        public string ImageUrl { get; set; }
    }
}