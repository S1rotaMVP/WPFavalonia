using Avalonia.Controls;
using WPF.Views;

namespace WPF.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            //ShowNotes();
             ShowAuth();
        }

        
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