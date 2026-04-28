using System;

namespace kursovya.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int BikeId { get; set; }
        public int Rating { get; set; } // 1-5
        public string Comment { get; set; }
        public DateTime Date { get; set; }
        public string UserName { get; set; }
    }
}