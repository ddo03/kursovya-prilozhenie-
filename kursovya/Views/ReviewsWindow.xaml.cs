using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using kursovya.Models;

namespace kursovya.Views
{
    public partial class ReviewsWindow : Window
    {
        private int currentBikeId;
        private string currentBikeName;
        private List<GlobalData.ReviewItem> allReviews;

        public ReviewsWindow(int bikeId, string bikeName)
        {
            InitializeComponent();
            currentBikeId = bikeId;
            currentBikeName = bikeName;
            txtTitle.Text = $"Отзывы о велосипеде: {bikeName}";
            LoadReviews();
        }

        private void LoadReviews()
        {
            // Загружаем отзывы из глобального хранилища для текущего велосипеда
            allReviews = GlobalData.GetReviewsByBikeId(currentBikeId).ToList();

            // Если отзывов нет, добавляем тестовые
            if (allReviews.Count == 0)
            {
                LoadTestReviews();
            }

            ReviewsItemsControl.ItemsSource = allReviews;
        }

        private void LoadTestReviews()
        {
            // Отзывы для Stels Navigator 700 (Id = 1)
            if (currentBikeId == 1)
            {
                AddTestReview("Александр", 5, "Отличный велосипед для прогулок по парку и лесу. Рама крепкая, переключение передач плавное. За два месяца использования никаких проблем. Рекомендую.");
                AddTestReview("Елена", 4, "Хороший велосипед, но седло показалось жестковатым. Пришлось купить специальную накладку. В остальном все отлично, катаюсь с удовольствием.");
                AddTestReview("Дмитрий", 5, "Брал в аренду несколько раз. Велосипед в хорошем состоянии, тормоза отрегулированы, колеса ровные. Отличный вариант для активного отдыха.");
                AddTestReview("Мария", 5, "Очень понравился велосипед. Муж брал его на рыбалку, по грунтовой дороге ехал отлично. Грязь не страшна, легко отмылся потом.");
                AddTestReview("Сергей", 4, "Хороший велосипед, но цена аренды немного выше средней. В остальном нареканий нет, все работает исправно.");
                AddTestReview("Анна", 5, "Катались всей семьей, дети в восторге. Велосипед удобный, управляется легко. Обязательно придем еще.");
            }
            // Отзывы для Forward Sport 2025 (Id = 2)
            else if (currentBikeId == 2)
            {
                AddTestReview("Максим", 5, "Отличный спортивный велосипед. Легкий, быстрый, хорошо разгоняется. Использую для тренировок по вечерам. Очень доволен.");
                AddTestReview("Татьяна", 4, "Велосипед хороший, но для городских дорог немного жестковат. На ровном асфальте едет отлично. Для активной езды подходит идеально.");
                AddTestReview("Павел", 5, "Беру этот велосипед уже третий раз. Отличное состояние, нареканий нет. Передачи переключаются четко, тормоза работают хорошо.");
                AddTestReview("Ирина", 4, "Муж брал этот велосипед на покатушки с друзьями. Говорит, что отличный вариант для скорости. Руль немного низковат для высокого роста, но привыкнуть можно.");
                AddTestReview("Андрей", 5, "Лучший велосипед в прокате. Быстрый, легкий, управляется отлично. Для любителей спортивной езды - самое то.");
            }
            // Отзывы для City Comfort (Id = 3)
            else if (currentBikeId == 3)
            {
                AddTestReview("Игорь", 4, "Хороший городской велосипед. Седло мягкое, посадка удобная, спина не устает. Для неспешных прогулок отлично подходит.");
                AddTestReview("Светлана", 5, "Очень удобный велосипед. Брала покататься по парку, впечатления только положительные. Сидеть комфортно, руль удобный. Рекомендую.");
                AddTestReview("Владимир", 4, "Неплохой велосипед для города. Ничего лишнего, все просто и надежно. Цена аренды адекватная. Ребенку тоже понравилось кататься.");
                AddTestReview("Ольга", 5, "Брала на выходные, катались с подругой. Очень комфортный, спина не болит, руки не устают. Отличный вариант для отдыха.");
            }
            // Отзывы для GT Avalanche Expert (Id = 4)
            else if (currentBikeId == 4)
            {
                AddTestReview("Роман", 5, "Профессиональный горный велосипед. Амортизация отличная, тормоза дисковые - сцепление хорошее даже на мокрой дороге. Для бездорожья идеальный вариант.");
                AddTestReview("Наталья", 5, "Муж брал этот велосипед для поездки в лес. Остался очень доволен. Говорит, что проходимость отличная, ямы и корни не страшны.");
                AddTestReview("Кирилл", 4, "Хороший велосипед. Дороговато, но качество чувствуется. Переключение передач четкое, тормоза работают отлично. Весит немного больше обычного, но для горного это нормально.");
                AddTestReview("Евгений", 5, "Брал на два дня покататься по пересеченной местности. Велосипед прошел испытание отлично. Ничего не отвалилось, не скрипит, тормоза работают четко. Рекомендую любителям активного отдыха.");
            }
            // Отзывы для Trek FX 3 (Id = 5)
            else if (currentBikeId == 5)
            {
                AddTestReview("Антон", 5, "Отличный гибрид! И по городу комфортно, и по грунтовке нормально. Очень доволен.");
                AddTestReview("Екатерина", 4, "Хороший велосипед, легкий и удобный. Единственное - руль широковат для узких дорожек, но привыкнуть можно.");
                AddTestReview("Денис", 5, "Брал на неделю, очень понравился. Плавный ход, передачи переключаются отлично.");
            }
            // Отзывы для Giant Escape 3 (Id = 6)
            else if (currentBikeId == 6)
            {
                AddTestReview("Марк", 4, "Неплохой городской велосипед для ежедневных поездок. Легкий, маневренный. Тормоза хорошие.");
                AddTestReview("Ксения", 5, "Очень стильный и удобный. Катаюсь на работу каждый день. Седло комфортное, спина не устает.");
            }
            // Отзывы для Merida Big Nine (Id = 7)
            else if (currentBikeId == 7)
            {
                AddTestReview("Олег", 5, "Настоящий внедорожник! По лесу летает как танк. Амортизация супер, тормоза дисковые.");
                AddTestReview("Инна", 5, "Муж в восторге, катается каждые выходные. Говорит, что это лучший велосипед за свои деньги.");
                AddTestReview("Вадим", 4, "Отличный горный велосипед. Немного тяжеловат, но это простительно.");
            }
            // Отзывы для Cube Aim Pro (Id = 8)
            else if (currentBikeId == 8)
            {
                AddTestReview("Герман", 5, "Немецкое качество чувствуется. Все детали надежные, сборка отличная.");
                AddTestReview("Алина", 4, "Хороший велосипед, сын доволен. Цена немного высоковата, но качество оправдывает.");
            }
            // Отзывы для Scott Sub Cross 10 (Id = 9)
            else if (currentBikeId == 9)
            {
                AddTestReview("Матвей", 5, "Отличный гибридный велосипед. Городской с элементами горного - очень удобно.");
                AddTestReview("Диана", 4, "Стильный дизайн, приятный цвет. Катается мягко, переключение передач плавное.");
            }
            // Отзывы для Author Aura 24 (Id = 10)
            else if (currentBikeId == 10)
            {
                AddTestReview("Вероника", 5, "Очень удобный женский велосипед. Рама низкая, садиться и слезать легко. Дизайн красивый!");
                AddTestReview("Рита", 5, "Лучший подарок для девушки! Легкий, маневренный, очень нравится кататься по парку.");
            }
            // Отзывы для Kona Dew Plus (Id = 11)
            else if (currentBikeId == 11)
            {
                AddTestReview("Станислав", 4, "Хороший городской велосипед с широкими колесами. Устойчивый, хорошо держит дорогу.");
                AddTestReview("Полина", 5, "Очень устойчивый, не страшны ямы и неровности. Муж взял себе, очень доволен.");
            }
            // Отзывы для Specialized Rockhopper (Id = 12)
            else if (currentBikeId == 12)
            {
                AddTestReview("Валерий", 5, "Легендарная модель! Геометрия рамы отличная, тормоза и переключение передач на высшем уровне.");
                AddTestReview("Людмила", 5, "Сын катается с друзьями по лесу, говорит что велосипед просто супер. Надежный, крепкий.");
                AddTestReview("Никита", 4, "Отличный велосипед, но цена кусается. Качество отличное, все работает как часы.");
            }
        }

        private void AddTestReview(string userName, int rating, string comment)
        {
            var testReview = new GlobalData.ReviewItem
            {
                UserName = userName,
                BikeId = currentBikeId,
                BikeName = currentBikeName,
                Date = DateTime.Now.AddDays(-new Random().Next(1, 30)),
                Rating = rating,
                Comment = comment
            };
            allReviews.Add(testReview);
            GlobalData.AddReview(testReview);
        }

        private void BtnSubmit_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtComment.Text))
            {
                MessageBox.Show("Пожалуйста, напишите ваш отзыв. Нам важно ваше мнение!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ComboBoxItem selectedRating = cmbRating.SelectedItem as ComboBoxItem;
            int rating = selectedRating != null ? int.Parse(selectedRating.Content.ToString().Replace("★", "")) : 5;

            var newReview = new GlobalData.ReviewItem
            {
                UserName = LoginWindow.CurrentUserName,
                BikeId = currentBikeId,
                BikeName = currentBikeName,
                Date = DateTime.Now,
                Rating = rating,
                Comment = txtComment.Text
            };

            // Сохраняем в глобальное хранилище
            GlobalData.AddReview(newReview);

            // Обновляем локальный список
            allReviews.Add(newReview);
            ReviewsItemsControl.ItemsSource = null;
            ReviewsItemsControl.ItemsSource = allReviews;

            txtComment.Text = "";
            cmbRating.SelectedIndex = 4;

            MessageBox.Show("Спасибо за ваш отзыв! Он сохранен и поможет другим пользователям.",
                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Метод для закрытия окна (для кнопки ✕)
        private void ButtonClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}