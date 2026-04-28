using System;
using System.Collections.Generic;
using System.Windows.Controls;

namespace kursovya.Views
{
    public partial class MyReviewsPage : Page
    {
        public class ReviewItem
        {
            public int Id { get; set; }
            public int BikeId { get; set; }
            public string BikeName { get; set; }
            public DateTime Date { get; set; }
            public int Rating { get; set; }
            public string Comment { get; set; }
            public string UserName { get; set; }
        }

        private List<ReviewItem> myReviews;

        public MyReviewsPage()
        {
            InitializeComponent();
            LoadMyReviews();
        }

        private void LoadMyReviews()
        {
            myReviews = new List<ReviewItem>
            {
                new ReviewItem
                {
                    Id = 1,
                    BikeId = 1,
                    BikeName = "Stels Navigator",
                    Date = DateTime.Now.AddDays(-14),
                    Rating = 5,
                    Comment = "Отличный велосипед. Брал на выходные, покатались с друзьями по парку. Все работало исправно, тормоза хорошие, переключение передач плавное. В следующий раз возьму снова.",
                    UserName = LoginWindow.CurrentUserName
                },
                new ReviewItem
                {
                    Id = 2,
                    BikeId = 2,
                    BikeName = "Forward Sport",
                    Date = DateTime.Now.AddDays(-7),
                    Rating = 4,
                    Comment = "Хороший спортивный велосипед. Легкий, быстрый. Для городских дорог немного жестковат, но на ровном асфальте едет отлично. В целом доволен.",
                    UserName = LoginWindow.CurrentUserName
                },
                new ReviewItem
                {
                    Id = 3,
                    BikeId = 4,
                    BikeName = "GT Avalanche",
                    Date = DateTime.Now.AddDays(-2),
                    Rating = 5,
                    Comment = "Отличный горный велосипед. Брали с мужем на природу, по лесу ехал отлично. Амортизация хорошая, тормоза работают четко. Дороговато, но качество отличное.",
                    UserName = LoginWindow.CurrentUserName
                }
            };

            ReviewsItemsControl.ItemsSource = myReviews;
        }

        public void AddReview(int bikeId, string bikeName, int rating, string comment)
        {
            myReviews.Add(new ReviewItem
            {
                Id = myReviews.Count + 1,
                BikeId = bikeId,
                BikeName = bikeName,
                Date = DateTime.Now,
                Rating = rating,
                Comment = comment,
                UserName = LoginWindow.CurrentUserName
            });

            ReviewsItemsControl.ItemsSource = null;
            ReviewsItemsControl.ItemsSource = myReviews;
        }
    }
}