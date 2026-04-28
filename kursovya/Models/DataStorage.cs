using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows;
using kursovya.Views;

namespace kursovya.Models
{
    public static class DataStorage
    {
        private static readonly string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bikerental_data.json");

        // Класс для сохранения всех данных
        public class AppData
        {
            public List<AdminPanelPage.BikeItem> Bikes { get; set; } = new List<AdminPanelPage.BikeItem>();
            public List<LoginWindow.RegisteredUser> Users { get; set; } = new List<LoginWindow.RegisteredUser>();
            public List<GlobalData.RentalItem> Rentals { get; set; } = new List<GlobalData.RentalItem>();
            public List<GlobalData.ReviewItem> Reviews { get; set; } = new List<GlobalData.ReviewItem>();
        }

        // Сохранить все данные
        public static void SaveData(AppData data)
        {
            try
            {
                string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Загрузить все данные
        public static AppData LoadData()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    return JsonSerializer.Deserialize<AppData>(json) ?? new AppData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return new AppData();
        }

        // Проверить, есть ли сохраненные данные
        public static bool HasSavedData()
        {
            return File.Exists(filePath);
        }

        // Очистить все данные (для тестирования)
        public static void ClearAllData()
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}