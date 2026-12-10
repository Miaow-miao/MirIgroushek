using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using MirIgroushek.Data;
using MirIgroushek.Models;

namespace MirIgroushek.Pages
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordTextBox.Password;

            if (login.Length == 0 || password.Length == 0)
            {
                MessageBox.Show("Введите логин и пароль.", "Не заполнены поля", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (AppDbContext context = new AppDbContext())
                {
                    User user = context.Users.Include("Role").FirstOrDefault(item => item.Login == login && item.Password == password);
                    if (user == null)
                    {
                        MessageBox.Show("Пользователь с таким логином и паролем не найден. Проверьте данные и попробуйте ещё раз.", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    MainWindow mainWindow = Application.Current.MainWindow as MainWindow;
                    if (mainWindow != null)
                    {
                        mainWindow.LoginUser(user);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось проверить учётную запись в базе данных. Проверьте подключение в App.config и убедитесь, что скрипт database.sql уже выполнен.\n\nПодробности: " + ex.Message, "Ошибка подключения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = Application.Current.MainWindow as MainWindow;
            if (mainWindow != null)
            {
                mainWindow.StartGuestSession();
            }
        }
    }
}
