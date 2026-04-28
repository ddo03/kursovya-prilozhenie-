using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using kursovya.Models;

namespace kursovya.Views
{
    public partial class BikeListPage : Page
    {
        private List<GlobalData.BikeItem> allBikes;

        public BikeListPage()
        {
            InitializeComponent();
            LoadBikes();
            LoadLocations();
        }

        // Загружаем велосипеды из глобального хранилища
        private void LoadBikes()
        {
            allBikes = new List<GlobalData.BikeItem>();

            foreach (var bike in GlobalData.Bikes)
            {
                allBikes.Add(new GlobalData.BikeItem
                {
                    Id = bike.Id,
                    Model = bike.Model,
                    Type = bike.Type,
                    Description = bike.Description,
                    Location = bike.Location,
                    PricePerHour = bike.PricePerHour,
                    PricePerDay = bike.PricePerDay,
                    IsAvailable = bike.IsAvailable
                });
            }

            BikesItemsControl.ItemsSource = allBikes;
        }

        // Обновить список (вызывается после добавления нового велосипеда)
        public void RefreshBikesList()
        {
            LoadBikes();
            LoadLocations();
        }

        private void LoadLocations()
        {
            var locations = allBikes.Select(b => b.Location).Distinct().ToList();
            locations.Insert(0, "Все");
            cmbLocation.ItemsSource = locations;
            cmbLocation.SelectedIndex = 0;
        }

        private void CmbLocation_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbLocation.SelectedItem == null || allBikes == null) return;
            string selectedLocation = cmbLocation.SelectedItem.ToString();

            if (selectedLocation == "Все")
                BikesItemsControl.ItemsSource = allBikes;
            else
                BikesItemsControl.ItemsSource = allBikes.Where(b => b.Location == selectedLocation).ToList();
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            cmbLocation.SelectedIndex = 0;
            BikesItemsControl.ItemsSource = allBikes;
        }

        private void BtnRent_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            GlobalData.BikeItem bike = button.Tag as GlobalData.BikeItem;

            if (bike != null && bike.IsAvailable)
            {
                // Создаем диалоговое окно для выбора часов
                var dialog = new Window
                {
                    Title = "Аренда велосипеда",
                    Width = 300,
                    Height = 200,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                    Owner = Window.GetWindow(this),
                    ResizeMode = ResizeMode.NoResize,
                    WindowStyle = WindowStyle.ToolWindow
                };

                var grid = new Grid { Margin = new Thickness(15) };
                grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                // Заголовок
                var titleBlock = new TextBlock
                {
                    Text = $"Аренда: {bike.Model}",
                    FontSize = 14,
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 0, 0, 15)
                };
                Grid.SetRow(titleBlock, 0);
                grid.Children.Add(titleBlock);

                // Метка
                var label = new TextBlock
                {
                    Text = "Выберите количество часов:",
                    Margin = new Thickness(0, 0, 0, 5)
                };
                Grid.SetRow(label, 1);
                grid.Children.Add(label);

                // ComboBox для выбора часов
                var hoursCombo = new ComboBox
                {
                    Width = 150,
                    Height = 30,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Margin = new Thickness(0, 0, 0, 15)
                };
                for (int i = 1; i <= 12; i++)
                {
                    hoursCombo.Items.Add($"{i} час(ов)");
                }
                hoursCombo.SelectedIndex = 0;
                Grid.SetRow(hoursCombo, 2);
                grid.Children.Add(hoursCombo);

                // Панель с кнопками
                var buttonPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Center
                };

                var okButton = new Button
                {
                    Content = "Арендовать",
                    Width = 100,
                    Height = 32,
                    Margin = new Thickness(0, 0, 10, 0),
                    Background = System.Windows.Media.Brushes.Green,
                    Foreground = System.Windows.Media.Brushes.White
                };

                var cancelButton = new Button
                {
                    Content = "Отмена",
                    Width = 80,
                    Height = 32,
                    Background = System.Windows.Media.Brushes.Gray,
                    Foreground = System.Windows.Media.Brushes.White
                };

                buttonPanel.Children.Add(okButton);
                buttonPanel.Children.Add(cancelButton);
                Grid.SetRow(buttonPanel, 3);
                grid.Children.Add(buttonPanel);

                dialog.Content = grid;

                int selectedHours = 1;
                hoursCombo.SelectionChanged += (s, args) =>
                {
                    string selected = hoursCombo.SelectedItem.ToString();
                    selectedHours = int.Parse(selected.Split(' ')[0]);
                };

                bool confirmed = false;
                okButton.Click += (s, args) =>
                {
                    confirmed = true;
                    dialog.Close();
                };

                cancelButton.Click += (s, args) => dialog.Close();

                dialog.ShowDialog();

                if (confirmed)
                {
                    decimal totalCost = bike.PricePerHour * selectedHours;

                    MessageBoxResult result = MessageBox.Show(
                        $"Арендовать {bike.Model} на {selectedHours} час(ов)?\n\n" +
                        $"Цена: {bike.PricePerHour} ₽/час\n" +
                        $"Итого: {totalCost} ₽\n\n" +
                        $"Продолжить?",
                        "Подтверждение аренды",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        // Создаем запись об аренде
                        var rental = new GlobalData.RentalItem
                        {
                            UserName = LoginWindow.CurrentUserName,
                            BikeId = bike.Id,
                            BikeName = bike.Model,
                            StartTime = DateTime.Now,
                            EndTime = DateTime.Now.AddHours(selectedHours),
                            TotalCost = totalCost,
                            Status = "Active"
                        };
                        GlobalData.AddRental(rental);

                        // Меняем статус в глобальном списке
                        var globalBike = GlobalData.Bikes.FirstOrDefault(b => b.Id == bike.Id);
                        if (globalBike != null)
                        {
                            globalBike.IsAvailable = false;
                        }
                        bike.IsAvailable = false;

                        // Сохраняем изменения
                        GlobalData.SaveBikes();
                        RefreshBikesList();

                        MessageBox.Show($"Велосипед \"{bike.Model}\" успешно арендован на {selectedHours} час(ов)!\n" +
                            $"Стоимость аренды: {totalCost} ₽\n\n" +
                            $"Желаем приятной поездки! 🚲",
                            "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            else if (bike != null && !bike.IsAvailable)
            {
                MessageBox.Show($"Извините, велосипед \"{bike.Model}\" временно недоступен для аренды.\n\nПожалуйста, выберите другой велосипед.",
                    "Недоступен", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnReviews_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            GlobalData.BikeItem bike = button.Tag as GlobalData.BikeItem;

            if (bike != null)
            {
                ReviewsWindow reviewsWindow = new ReviewsWindow(bike.Id, bike.Model);
                reviewsWindow.Owner = Window.GetWindow(this);
                reviewsWindow.ShowDialog();
            }
        }
    }
}