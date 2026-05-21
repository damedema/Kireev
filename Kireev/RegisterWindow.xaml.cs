using System;
using System.Windows;
using Kireev.Services;
namespace Kireev.Views
{
    public partial class RegisterWindow : Window
    {
        private ApiService _apiService;
        public RegisterWindow()
        {
            InitializeComponent();
            _apiService = new ApiService();
        }
        private async void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text.Trim();
            string password = PasswordBox.Password;
            string fullName = FullNameBox.Text.Trim();
            string phone = PhoneBox.Text.Trim();
            string email = EmailBox.Text.Trim();
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(fullName))
            {
                ErrorText.Text = "Заполните логин, пароль и ФИО";
                return;
            }
            RegisterButton.IsEnabled = false;
            RegisterButton.Content = "Отправка...";
            ErrorText.Text = "";
            var result = await _apiService.RegisterAsync(username, password, fullName, phone, email);
            if (result.Success)
            {
                MessageBox.Show(result.Message, "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            else
            {
                ErrorText.Text = result.Message;
                RegisterButton.Content = "Зарегистрироваться";
                RegisterButton.IsEnabled = true;
            }
        }
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}