using Avalonia.Controls;
using System;
using System.Collections.ObjectModel;
using Avalonia.Media;

namespace WPF
{
    using Avalonia.Interactivity;
    using Avalonia.Media;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    public class Note : INotifyPropertyChanged
    {
        private string _title;
        private string _content;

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




    public partial class MainWindow : Window
    {
        public ObservableCollection<Note> Notes { get; set; } = new ObservableCollection<Note>();
        public MainWindow()
        {
            InitializeComponent();

            NotesList.ItemsSource = Notes;
        }


        private void BtnSaveNote_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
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



        private void NotesList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {

            if (NotesList.SelectedItem is Note selectedNote)
            {

                TitleEditor.Text = selectedNote.Title;
                NoteEditor.Text = selectedNote.Content;
            }
        }

        private void BtnDeleteNote_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (NotesList.SelectedItem is Note selectedNote)
            {

                Notes.Remove(selectedNote);


                TitleEditor.Text = "";
                NoteEditor.Text = "";
                NotesList.SelectedItem = null;
            }
        }

        private void SearchBox_KeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
        {
            string searchText = SearchBox.Text?.ToLower() ?? "";

            if (string.IsNullOrWhiteSpace(searchText))
            {
                // Якщо пошук порожній — показуємо всі нотатки
                NotesList.ItemsSource = Notes;
            }
            else
            {
                // Створюємо тимчасовий відфільтрований список
                var filtered = new System.Collections.Generic.List<Note>();
                foreach (var note in Notes)
                {
                    if (note.Title.ToLower().Contains(searchText))
                    {
                        filtered.Add(note);
                    }
                }
                NotesList.ItemsSource = filtered;
            }
        }

                 // Для кнопки B (Жирний)
        private void BtnBold_Click(object? sender, RoutedEventArgs e)
        {
            NoteEditor.FontWeight = NoteEditor.FontWeight == FontWeight.Bold
                ? FontWeight.Normal
                : FontWeight.Bold;
        }

        // Для кнопки I (Курсив)
        private void BtnItalic_Click(object? sender, RoutedEventArgs e)
        {
            NoteEditor.FontStyle = NoteEditor.FontStyle == FontStyle.Italic
                ? FontStyle.Normal
                : FontStyle.Italic;
        }

        // Для кнопки U (Підкреслений)
        private void BtnUnderline_Click(object? sender, RoutedEventArgs e)
        {

        }
    }

}   
