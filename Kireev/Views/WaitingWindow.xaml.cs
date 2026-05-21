using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Threading;
namespace Kireev.Views
{
    public partial class WaitingWindow : Window
    {
        private DispatcherTimer timer;
        private int remainingSeconds;
        private int totalSeconds;
        private Random random = new Random();
        private Dictionary<string, int> serviceTimes = new Dictionary<string, int>();
        public WaitingWindow(string service)
        {
            InitializeComponent();
            serviceTimes.Add("Обследование", 12);
            serviceTimes.Add("Стоматология", 15);
            serviceTimes.Add("Кардиология", 20);
            serviceTimes.Add("Офтальмология", 18);
            serviceTimes.Add("Анализы", 10);
            serviceTimes.Add("Рентген", 14);
            serviceTimes.Add("Лечение руки", 16);
            ServiceNameText.Text = service;
            int cabinet = random.Next(101, 121);
            CabinetNumberText.Text = cabinet.ToString();
            if (serviceTimes.ContainsKey(service))
            {
                totalSeconds = serviceTimes[service];
            }
            else
            {
                totalSeconds = 15;
            }
            remainingSeconds = totalSeconds;
            TimerText.Text = FormatTime(remainingSeconds);
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (remainingSeconds > 0)
            {
                remainingSeconds--;
                TimerText.Text = FormatTime(remainingSeconds);
                double progress = ((double)(totalSeconds - remainingSeconds) / totalSeconds) * 100;
                ProgressBar.Value = progress;
            }
            if (remainingSeconds <= 0)
            {
                timer.Stop();
                TimerText.Text = "00:00";
                ProgressBar.Value = 100;
                ReadyBorder.Visibility = Visibility.Visible;
                CancelButton.Content = "🏥 Пройти к врачу";
                CancelButton.Background = System.Windows.Media.Brushes.Green;
            }
        }
        private string FormatTime(int seconds)
        {
            int minutes = seconds / 60;
            int secs = seconds % 60;
            return $"{minutes:D2}:{secs:D2}";
        }
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            if (remainingSeconds > 0)
            {
                timer.Stop();
                MessageBox.Show("Запись отменена. Вы можете записаться снова.", "Запись отменена", MessageBoxButton.OK, MessageBoxImage.Information);
                ServicesWindow servicesWindow = new ServicesWindow();
                servicesWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show($"Пройдите в кабинет {CabinetNumberText.Text}. Вас ждёт врач!", "Приём начинается", MessageBoxButton.OK, MessageBoxImage.Information);
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
        }
        private void Window_Closed(object sender, EventArgs e)
        {
            if (timer != null && timer.IsEnabled)
            {
                timer.Stop();
            }
        }
    }
}