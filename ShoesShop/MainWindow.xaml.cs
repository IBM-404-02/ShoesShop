using System;
using System.Data.Entity;
using System.Data.Entity.Core;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;

namespace ShoesShop
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += (sender, args) => LoginTextBox.Focus();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = LoginPasswordBox.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowMessage("Введите логин и пароль.", MessageBoxImage.Information);
                return;
            }

            AppUser user;
            try
            {
                user = Core.Context.AppUser.AsNoTracking()
                    .Include(item => item.UserRole)
                    .FirstOrDefault(item => item.Login == login);
            }
            catch (Exception error) when (error is EntityException || error is SqlException || error is InvalidOperationException)
            {
                ShowConnectionError();
                return;
            }

            if (user == null || user.DemoPassword != password)
            {
                ShowMessage("Проверьте логин и пароль и повторите вход.", MessageBoxImage.Warning);
                return;
            }

            OpenCatalog(user);
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            OpenCatalog(null);
        }

        private void OpenCatalog(AppUser user)
        {
            var catalog = new CatalogWindow(user);
            try
            {
                catalog.LoadProducts();
            }
            catch (Exception error) when (error is EntityException || error is SqlException || error is InvalidOperationException)
            {
                ShowConnectionError();
                return;
            }

            LoginTextBox.Clear();
            LoginPasswordBox.Clear();
            catalog.ReturnToLogin += (sender, args) =>
            {
                Show();
                Activate();
                LoginTextBox.Focus();
                catalog.Close();
            };
            catalog.Closed += (sender, args) =>
            {
                if (!IsVisible)
                    Close();
            };

            catalog.Show();
            Hide();
            catalog.Activate();
        }

        private void ShowConnectionError()
        {
            ShowMessage("Проверьте подключение к базе ShoesShopExam и повторите попытку.", MessageBoxImage.Error);
        }

        private void ShowMessage(string message, MessageBoxImage icon)
        {
            MessageBox.Show(this, message, Title, MessageBoxButton.OK, icon);
        }
    }
}
