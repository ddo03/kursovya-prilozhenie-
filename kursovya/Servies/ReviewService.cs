using System;
using System.Collections.Generic;
using System.Linq;
using kursovya.Models;

namespace kursovya.Services
{
    public static class ReviewService
    {
        private static List<Review> _reviews = new List<Review>();

        public static void AddReview(int userId, int bikeId, int rating, string comment, string userName)
        {
            var review = new Review
            {
                Id = _reviews.Count + 1,
                UserId = userId,
                BikeId = bikeId,
                Rating = rating,
                Comment = comment,
                Date = DateTime.Now,
                UserName = userName
            };
            _reviews.Add(review);
        }

        public static List<Review> GetReviewsForBike(int bikeId)
        {
            return _reviews.Where(r => r.BikeId == bikeId).OrderByDescending(r => r.Date).ToList();
        }

        public static List<Review> GetAllReviews()
        {
            return _reviews.OrderByDescending(r => r.Date).ToList();
        }

        public static double GetAverageRatingForBike(int bikeId)
        {
            var reviews = _reviews.Where(r => r.BikeId == bikeId);
            if (!reviews.Any()) return 0;
            return reviews.Average(r => r.Rating);
        }
    }
}