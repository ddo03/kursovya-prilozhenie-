using System;
using System.Collections.Generic;
using System.Linq;
using kursovya.Models;

namespace kursovya.Services
{
    public static class RentalService
    {
        private static List<Rental> _rentals = new List<Rental>();
        private static int _nextId = 1;

        public static bool RentBike(int userId, int bikeId, string rentalPoint)
        {
            var bike = BikeService.GetBikeById(bikeId);
            if (bike == null || !bike.IsAvailable)
                return false;

            var rental = new Rental
            {
                Id = _nextId++,
                UserId = userId,
                BikeId = bikeId,
                StartTime = DateTime.Now,
                Status = "Active",
                RentalPoint = rentalPoint
            };

            _rentals.Add(rental);
            bike.IsAvailable = false;
            BikeService.UpdateBike(bike);
            return true;
        }

        public static bool ReturnBike(int rentalId, string returnPoint)
        {
            var rental = _rentals.FirstOrDefault(r => r.Id == rentalId);
            if (rental == null || rental.Status != "Active")
                return false;

            rental.EndTime = DateTime.Now;
            rental.ReturnPoint = returnPoint;
            rental.Status = "Completed";

            // Расчет стоимости (пример: почасовая оплата)
            var hours = (decimal)(rental.EndTime.Value - rental.StartTime).TotalHours;
            var bike = BikeService.GetBikeById(rental.BikeId);
            rental.TotalCost = hours * bike.PricePerHour;

            if (rental.TotalCost < bike.PricePerHour)
                rental.TotalCost = bike.PricePerHour; // Минимум 1 час

            // Освобождаем велосипед
            bike.IsAvailable = true;
            BikeService.UpdateBike(bike);

            return true;
        }

        public static List<Rental> GetUserRentals(int userId)
        {
            return _rentals.Where(r => r.UserId == userId).OrderByDescending(r => r.StartTime).ToList();
        }

        public static List<Rental> GetAllRentals()
        {
            return _rentals.OrderByDescending(r => r.StartTime).ToList();
        }

        public static Rental GetActiveRentalForUser(int userId)
        {
            return _rentals.FirstOrDefault(r => r.UserId == userId && r.Status == "Active");
        }
    }
}