using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WPF
{
    // Клас моделі нотатки
    public class Note : INotifyPropertyChanged
    {
        private string _title = "";
        private string _content = "";

        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); }
        }

        public string Content
        {
            get => _content;
            set { _content = value; OnPropertyChanged(); }
        }

        public DateTime LastModified { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public partial class NotesView : UserControl
    {
        public ObservableCollection<Note> Notes { get; set; } = new ObservableCollection<Note>();

        public NotesView()
        {
            InitializeComponent();

            // Підключаємо дані списку
            NotesList.ItemsSource = Notes;

            // Підключаємо менеджер мови для перекладів
            this.DataContext = LanguageManager.Instance;
        }

        // Збереження або оновлення нотатки
        private void BtnSaveNote_Click(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleEditor.Text)) return;

            if (NotesList.SelectedItem is Note selectedNote)
            {
                selectedNote.Title = TitleEditor.Text;
                selectedNote.Content = NoteEditor.Text;
                selectedNote.LastModified = DateTime.Now;
                NotesList.SelectedItem = null;
            }
            else
            {
                var newNote = new Note
                {
                    Title = TitleEditor.Text,
                    Content = NoteEditor.Text,
                    LastModified = DateTime.Now
                };
                Notes.Add(newNote);
            }

            TitleEditor.Text = "";
            NoteEditor.Text = "";
        }

        // Вибір нотатки зі списку
        private void NotesList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (NotesList.SelectedItem is Note selectedNote)
            {
                TitleEditor.Text = selectedNote.Title;
                NoteEditor.Text = selectedNote.Content;
            }
        }

        // Видалення нотатки
        private void BtnDeleteNote_Click(object? sender, RoutedEventArgs e)
        {
            if (NotesList.SelectedItem is Note selectedNote)
            {
                Notes.Remove(selectedNote);
                TitleEditor.Text = "";
                NoteEditor.Text = "";
                NotesList.SelectedItem = null;
            }
        }

        // Пошук по заголовках
        private void SearchBox_KeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
        {
            string searchText = SearchBox.Text?.ToLower() ?? "";

            if (string.IsNullOrWhiteSpace(searchText))
            {
                NotesList.ItemsSource = Notes;
            }
            else
            {
                var filtered = new System.Collections.Generic.List<Note>();
                foreach (var note in Notes)
                {
                    if (note.Title.ToLower().Contains(searchText))
                        filtered.Add(note);
                }
                NotesList.ItemsSource = filtered;
            }
        }

        // Перехід до налаштувань
        private void BtnSettings_Click(object? sender, RoutedEventArgs e)
        {
            if (this.VisualRoot is MainWindow mainWin)
            {
                mainWin.ShowSettings();
            }
        }

        // Стилізація тексту
        private void BtnBold_Click(object? sender, RoutedEventArgs e)
        {
            NoteEditor.FontWeight = NoteEditor.FontWeight == FontWeight.Bold ? FontWeight.Normal : FontWeight.Bold;
        }

        private void BtnItalic_Click(object? sender, RoutedEventArgs e)
        {
            NoteEditor.FontStyle = NoteEditor.FontStyle == FontStyle.Italic ? FontStyle.Normal : FontStyle.Italic;
        }

        private void BtnUnderline_Click(object? sender, RoutedEventArgs e)
        {
            // Підкреслення реалізується через текстові блоки, залишаємо для дизайну
        }
    }
}