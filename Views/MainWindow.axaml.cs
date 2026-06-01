using Avalonia.Controls;
using SafeNotes.Views;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using System;

namespace SafeNotes.Views
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer _inactivityTimer;

        public MainWindow()
        {
            InitializeComponent();

            
            _inactivityTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMinutes(1)
            };
            _inactivityTimer.Tick += OnInactivityTimerTick;

            // Слухаємо глобальні події для скидання таймера
            this.AddHandler(InputElement.PointerMovedEvent, ResetTimer, RoutingStrategies.Tunnel);
            this.AddHandler(InputElement.KeyDownEvent, ResetTimer, RoutingStrategies.Tunnel);

            ShowAuth();
        }

        private void ResetTimer(object? sender, RoutedEventArgs e)
        {
            // Якщо таймер увімкнений, скидаємо його при активності
            if (_inactivityTimer.IsEnabled)
            {
                _inactivityTimer.Stop();
                _inactivityTimer.Start();
            }
        }

        private void OnInactivityTimerTick(object? sender, EventArgs e)
        {
            _inactivityTimer.Stop();
            ShowAuth(); // Час вийшов - викидаємо на логін
        }

        public void StartInactivityTimer() => _inactivityTimer.Start();
        public void StopInactivityTimer() => _inactivityTimer.Stop();

        public void ShowAuth()
        {
            MainContentHolder.Content = new AuthView();
        }

        public void ShowNotes()
        {
            MainContentHolder.Content = new NotesView();
        }

        public void ShowSettings()
        {
            MainContentHolder.Content = new SettingsView();
        }
    }
}