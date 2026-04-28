using System.Windows;
using System.Windows.Controls;

namespace kursovya.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            InitializeMainWindow();
        }

        private void InitializeMainWindow()
        {
            txtUserInfo.Text = LoginWindow.CurrentUserName;

            if (LoginWindow.CurrentUserRole == "Admin")
            {
                btnAdminPanel.Visibility = Visibility.Visible;
            }

            LoadAvailableBikes();
        }

        private void LoadAvailableBikes()
        {
            BikeListPage bikeListPage = new BikeListPage();
            ContentFrame.Navigate(bikeListPage);
        }

        private void BtnAvailableBikes_Click(object sender, RoutedEventArgs e)
        {
            BikeListPage bikeListPage = new BikeListPage();
            ContentFrame.Navigate(bikeListPage);
        }

        private void BtnMyRentals_Click(object sender, RoutedEventArgs e)
        {
            MyRentalsPage myRentalsPage = new MyRentalsPage();
            ContentFrame.Navigate(myRentalsPage);
        }

        private void BtnMyReviews_Click(object sender, RoutedEventArgs e)
        {
            MyReviewsPage myReviewsPage = new MyReviewsPage();
            ContentFrame.Navigate(myReviewsPage);
        }

        private void BtnAdminPanel_Click(object sender, RoutedEventArgs e)
        {
            if (LoginWindow.CurrentUserRole == "Admin")
            {
                AdminPanelPage adminPanelPage = new AdminPanelPage();
                ContentFrame.Navigate(adminPanelPage);
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите выйти?",
                "Выход", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                this.Close();
                LoginWindow loginWindow = new LoginWindow();
                loginWindow.Show();
            }
        }
    }
}