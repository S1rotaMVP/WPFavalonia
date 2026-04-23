using Avalonia.Controls;
using Avalonia.Interactivity;
using SafeNotes.Services;
namespace SafeNotes.Views
{
    public partial class SettingsView : UserControl
    {
        public SettingsView()
        {
            InitializeComponent();
            
            this.DataContext = LanguageManager.Instance;
        }

        // Логіка перемикання мови
        private void LanguageComboBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                LanguageManager.Instance.IsUkrainian = (comboBox.SelectedIndex == 0);
            }
        }

        // Повернення до нотаток
        private void BtnBack_Click(object? sender, RoutedEventArgs e)
        {
            if (this.VisualRoot is MainWindow mainWin)
                mainWin.ShowNotes();
        }

        // логіка виходу з акаунту
        private void BtnLogout_Click(object? sender, RoutedEventArgs e)
        {
            // 1. Скидаємо пошту поточного користувача на стандартне значення
            LanguageManager.Instance.CurrentUserEmail = "guest";

            // 2. перемикаємо контент на вікно входу
            if (this.VisualRoot is MainWindow mainWin)
            {
                mainWin.ShowAuth();
            }
        }
    }
}