using Avalonia.Controls;
using Avalonia.Interactivity;

namespace WPF
{
    public partial class SettingsView : UserControl
    {
        public SettingsView()
        {
            InitializeComponent();
            this.DataContext = LanguageManager.Instance;
        }

        private void LanguageComboBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                // 0 - Українська, 1 - English
                LanguageManager.Instance.IsUkrainian = (comboBox.SelectedIndex == 0);
            }
        }

        private void BtnBack_Click(object? sender, RoutedEventArgs e)
        {
            // Повертаємося до нотаток через головне вікно
            if (this.VisualRoot is MainWindow mainWin)
            {
                mainWin.ShowNotes();
            }
        }
    }
}