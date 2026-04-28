using System;

namespace kursovya.Models
{
    public class Rental
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int BikeId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public decimal TotalCost { get; set; }
        public string Status { get; set; } // "Active", "Completed", "Cancelled"
        public string RentalPoint { get; set; }
        public string ReturnPoint { get; set; }
    }
}