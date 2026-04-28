using kursovya.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace kursovya.Views
{
    public partial class MyRentalsPage : Page
    {
        private List<GlobalData.RentalItem> myRentals;

        public MyRentalsPage()
        {
            InitializeComponent();
            LoadMyRentals();
        }

        private void LoadMyRentals()
        {
            // Загружаем аренды только текущего пользователя
            myRentals = GlobalData.GetRentalsByUserName(LoginWindow.CurrentUserName).ToList();

            // Сортируем: сначала активные, потом завершенные
            myRentals = myRentals.OrderByDescending(r => r.Status == "Active").ThenByDescending(r => r.StartTime).ToList();

            RentalsItemsControl.ItemsSource = myRentals;

            // Обновляем видимость кнопок "Вернуть"
            UpdateReturnButtonsVisibility();
        }

        public void RefreshRentals()
        {
            LoadMyRentals();
        }

        private void UpdateReturnButtonsVisibility()
        {
            // Обновляем видимость кнопок после загрузки контейнеров
            if (RentalsItemsControl.ItemContainerGenerator.Status == System.Windows.Controls.Primitives.GeneratorStatus.ContainersGenerated)
            {
                for (int i = 0; i < myRentals.Count; i++)
                {
                    var container = RentalsItemsControl.ItemContainerGenerator.ContainerFromIndex(i);
                    if (container != null)
                    {
                        var button = FindVisualChild<Button>(container);
                        if (button != null && button.Name == "btnReturn")
                        {
                            button.Visibility = myRentals[i].Status == "Active" ? Visibility.Visible : Visibility.Collapsed;
                        }
                    }
                }
            }
        }

        private T FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T result)
                    return result;

                var descendant = FindVisualChild<T>(child);
                if (descendant != null)
                    return descendant;
            }
            return null;
        }

        private void BtnReturn_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            GlobalData.RentalItem rental = button.Tag as GlobalData.RentalItem;

            if (rental != null && rental.Status == "Active")
            {
                MessageBoxResult result = MessageBox.Show($"Вы уверены, что хотите вернуть велосипед \"{rental.BikeName}\"?",
                    "Подтверждение возврата", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    // Меняем статус аренды
                    rental.Status = "Completed";
                    GlobalData.UpdateRental(rental);

                    // Возвращаем велосипед в доступные
                    var bike = GlobalData.Bikes.FirstOrDefault(b => b.Id == rental.BikeId);
                    if (bike != null)
                    {
                        bike.IsAvailable = true;
                        GlobalData.SaveBikes();
                    }

                    // Обновляем отображение
                    LoadMyRentals();

                    MessageBox.Show($"Велосипед \"{rental.BikeName}\" успешно возвращен!",
                        "Возврат", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void RentalsItemsControl_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateReturnButtonsVisibility();
        }
    }
}