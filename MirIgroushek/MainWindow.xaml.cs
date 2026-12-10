using System.Windows;
using System.Windows.Controls;
using MirIgroushek.Models;
using MirIgroushek.Pages;

namespace MirIgroushek
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            ResetToLogin();
        }

        public void LoginUser(User user)
        {
            Session.CurrentUser = user;
            Session.CurrentRoleName = user.Role.Name;
            Session.CurrentFullName = user.FullName;
            Session.IsGuest = false;
            ShowWorkspace();
            MainFrame.Navigate(new CatalogPage());
        }

        public void StartGuestSession()
        {
            Session.CurrentUser = null;
            Session.CurrentRoleName = "Гость";
            Session.CurrentFullName = "Гость";
            Session.IsGuest = true;
            ShowWorkspace();
            MainFrame.Navigate(new CatalogPage());
        }

        private void ShowWorkspace()
        {
            SessionPanel.Visibility = Visibility.Visible;
            CurrentUserText.Text = Session.CurrentFullName + " · " + Session.CurrentRoleName;
            if (Session.CanManageCatalog)
            {
                OrdersButton.Visibility = Visibility.Visible;
            }
            else
            {
                OrdersButton.Visibility = Visibility.Collapsed;
            }

            if (Session.IsGuest)
            {
                LogoutButton.Content = "Ко входу";
            }
            else
            {
                LogoutButton.Content = "Выйти";
            }
        }

        public void ResetToLogin()
        {
            Session.Clear();
            SessionPanel.Visibility = Visibility.Collapsed;
            OrdersButton.Visibility = Visibility.Collapsed;
            MainFrame.Navigate(new LoginPage());
        }

        private void ProductsButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CatalogPage());
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            if (Session.CanManageCatalog)
            {
                MainFrame.Navigate(new OrdersPage());
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            ResetToLogin();
        }
    }
}
