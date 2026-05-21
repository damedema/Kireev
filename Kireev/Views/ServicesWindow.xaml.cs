using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
namespace Kireev.Views
{
    public partial class ServicesWindow : Window
    {
        public ServicesWindow()
        {
            InitializeComponent();
        }
        private void ServiceCard_Click(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            string serviceName = border?.Tag?.ToString();
            if (!string.IsNullOrEmpty(serviceName))
            {
                WaitingWindow waitingWindow = new WaitingWindow(serviceName);
                waitingWindow.Show();
                this.Close();
            }
        }
        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}