using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using WPF.Models;
using WPF.Services;

namespace WPF.Views
{
    public partial class NotesView : UserControl
    {
        public ObservableCollection<Note> Notes { get; set; } = new ObservableCollection<Note>();
        private string UserFilePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", $"{LanguageManager.Instance.CurrentUserEmail}_notes.json");

        public NotesView()
        {
            InitializeComponent();
            NotesList.ItemsSource = Notes;
            this.DataContext = LanguageManager.Instance;
            LoadNotesFromFile();
        }

        private void BtnSaveNote_Click(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleEditor.Text)) return;
            if (NotesList.SelectedItem is Note selectedNote) { selectedNote.Title = TitleEditor.Text; selectedNote.Content = NoteEditor.Text; selectedNote.LastModified = DateTime.Now; NotesList.SelectedItem = null; }
            else { Notes.Add(new Note { Title = TitleEditor.Text, Content = NoteEditor.Text, LastModified = DateTime.Now }); }
            TitleEditor.Text = ""; NoteEditor.Text = ""; SaveNotesToFile();
        }

        private void SaveNotesToFile()
        {
            try
            {
                var opt = new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
                File.WriteAllText(UserFilePath, JsonSerializer.Serialize(Notes, opt));
            }
            catch { }
        }

        private void LoadNotesFromFile()
        {
            if (!File.Exists(UserFilePath)) { Notes.Clear(); return; }
            try
            {
                var loaded = JsonSerializer.Deserialize<ObservableCollection<Note>>(File.ReadAllText(UserFilePath));
                if (loaded != null) { Notes.Clear(); foreach (var n in loaded) Notes.Add(n); }
            }
            catch { }
        }

        private void NotesList_SelectionChanged(object? sender, SelectionChangedEventArgs e) { if (NotesList.SelectedItem is Note s) { TitleEditor.Text = s.Title; NoteEditor.Text = s.Content; } }
        private void BtnDeleteNote_Click(object? sender, RoutedEventArgs e) { if (NotesList.SelectedItem is Note s) { Notes.Remove(s); TitleEditor.Text = ""; NoteEditor.Text = ""; SaveNotesToFile(); } }
        private void BtnSettings_Click(object? sender, RoutedEventArgs e) { if (this.VisualRoot is MainWindow mainWin) mainWin.ShowSettings(); }
        private void SearchBox_KeyUp(object? sender, Avalonia.Input.KeyEventArgs e) { /* твій старий код пошуку */ }
        private void BtnBold_Click(object? sender, RoutedEventArgs e) => NoteEditor.FontWeight = NoteEditor.FontWeight == Avalonia.Media.FontWeight.Bold ? Avalonia.Media.FontWeight.Normal : Avalonia.Media.FontWeight.Bold;
        private void BtnItalic_Click(object? sender, RoutedEventArgs e) => NoteEditor.FontStyle = NoteEditor.FontStyle == Avalonia.Media.FontStyle.Italic ? Avalonia.Media.FontStyle.Normal : Avalonia.Media.FontStyle.Italic;
        private void BtnUnderline_Click(object? sender, RoutedEventArgs e) { }
    }
}