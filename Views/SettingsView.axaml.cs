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

        private void LanguageComboBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                LanguageManager.Instance.IsUkrainian = (comboBox.SelectedIndex == 0);
            }
        }

        private void BtnBack_Click(object? sender, RoutedEventArgs e)
        {
            if (this.VisualRoot is MainWindow mainWin)
                mainWin.ShowNotes();
        }

        private void BtnLogout_Click(object? sender, RoutedEventArgs e)
        {
            LanguageManager.Instance.CurrentUserEmail = "guest";
            LanguageManager.Instance.CurrentSessionKey = null; // Î÷èùóºìî êëş÷ ñåñ³¿ äëÿ áåçïåêè!

            if (this.VisualRoot is MainWindow mainWin)
            {
                mainWin.StopInactivityTimer(); // ÂÈÌÈÊÀªÌÎ ÒÀÉÌÅĞ ÏĞÈ ÂÈÕÎÄ²
                mainWin.ShowAuth();
            }
        }
    }
}