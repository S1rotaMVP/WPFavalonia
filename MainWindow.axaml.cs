using Avalonia.Controls;

namespace WPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ShowNotes();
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