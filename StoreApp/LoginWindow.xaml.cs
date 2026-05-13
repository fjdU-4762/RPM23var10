using System;
using System.Windows;

namespace StoreApp
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var result = await ApiHelper.LoginAsync(login, password);

                if (result != null)
                {
                    // Получаем ФИО пользователя
                    string userFullName = $"{result.userSurname} {result.userName}".Trim();

                    // Создаём главное окно
                    var mainWindow = new MainWindow(userFullName);

                    // Делаем его главным окном приложения
                    Application.Current.MainWindow = mainWindow;

                    // Показываем главное окно
                    mainWindow.Show();

                    // Закрываем окно авторизации
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}