using System;
using System.Windows;
using System.Windows.Controls;

namespace kursovya.Views
{
    public partial class BikeEditWindow : Window
    {
        public AdminPanelPage.BikeItem EditingBike { get; private set; }
        public bool IsEditMode { get; private set; }

        // Конструктор для добавления нового велосипеда
        public BikeEditWindow()
        {
            InitializeComponent();
            IsEditMode = false;
            EditingBike = new AdminPanelPage.BikeItem();
            txtTitle.Text = "➕ Добавление велосипеда";
            btnSave.Content = "Добавить";
            this.Title = "Добавление велосипеда";
        }

        // Конструктор для редактирования существующего велосипеда
        public BikeEditWindow(AdminPanelPage.BikeItem bike)
        {
            InitializeComponent();
            IsEditMode = true;
            EditingBike = bike;
            txtTitle.Text = "✏️ Редактирование велосипеда";
            btnSave.Content = "Сохранить";
            this.Title = $"Редактирование: {bike.Model}";
            LoadBikeData();
        }

        private void LoadBikeData()
        {
            if (EditingBike != null)
            {
                txtModel.Text = EditingBike.Model;
                txtLocation.Text = EditingBike.Location;
                txtPricePerHour.Text = EditingBike.PricePerHour.ToString();
                txtPricePerDay.Text = EditingBike.PricePerDay.ToString();
                txtDescription.Text = EditingBike.Description;

                // Устанавливаем тип в ComboBox
                for (int i = 0; i < cmbType.Items.Count; i++)
                {
                    var item = cmbType.Items[i] as ComboBoxItem;
                    if (item != null && item.Content.ToString() == EditingBike.Type)
                    {
                        cmbType.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // Проверка заполнения обязательных полей
            if (string.IsNullOrWhiteSpace(txtModel.Text))
            {
                MessageBox.Show("Введите модель велосипеда!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtModel.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                MessageBox.Show("Введите локацию!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtLocation.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPricePerHour.Text))
            {
                MessageBox.Show("Введите цену за час!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPricePerHour.Focus();
                return;
            }

            if (!decimal.TryParse(txtPricePerHour.Text, out decimal pricePerHour))
            {
                MessageBox.Show("Введите корректную цену за час (цифрами)!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPricePerHour.Text = "";
                txtPricePerHour.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPricePerDay.Text))
            {
                MessageBox.Show("Введите цену за день!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPricePerDay.Focus();
                return;
            }

            if (!decimal.TryParse(txtPricePerDay.Text, out decimal pricePerDay))
            {
                MessageBox.Show("Введите корректную цену за день (цифрами)!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPricePerDay.Text = "";
                txtPricePerDay.Focus();
                return;
            }

            if (pricePerHour <= 0 || pricePerDay <= 0)
            {
                MessageBox.Show("Цена должна быть больше нуля!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Получаем выбранный тип
            string selectedType = "Городской";
            if (cmbType.SelectedItem != null)
            {
                var item = cmbType.SelectedItem as ComboBoxItem;
                selectedType = item.Content.ToString();
            }

            // Заполняем данные велосипеда
            EditingBike.Model = txtModel.Text;
            EditingBike.Type = selectedType;
            EditingBike.Location = txtLocation.Text;
            EditingBike.PricePerHour = pricePerHour;
            EditingBike.PricePerDay = pricePerDay;
            EditingBike.Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? "Нет описания" : txtDescription.Text;
            EditingBike.IsAvailable = true;

            if (IsEditMode)
            {
                MessageBox.Show($"Велосипед \"{EditingBike.Model}\" успешно обновлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                // Генерируем новый ID для нового велосипеда
                Random rand = new Random();
                EditingBike.Id = rand.Next(100, 999);
                MessageBox.Show($"Велосипед \"{EditingBike.Model}\" успешно добавлен в каталог!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }

            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        // Метод для закрытия окна через крестик
        private void ButtonClose_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}