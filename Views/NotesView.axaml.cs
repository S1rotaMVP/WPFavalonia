using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using SafeNotes.Models;
using SafeNotes.Services;

namespace SafeNotes.Views
{
    public partial class NotesView : UserControl
    {
        public ObservableCollection<Note> Notes { get; set; } = new ObservableCollection<Note>();

        private string UserFilePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", $"{LanguageManager.Instance.CurrentUserEmail}_notes.json");
        private string PhotosDirectory => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Photos");

        public NotesView()
        {
            InitializeComponent();
            this.DataContext = LanguageManager.Instance;

            LoadNotesFromFile();
            NotesList.ItemsSource = Notes;
            RefreshTags();
        }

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
                var newNote = new Note { Title = TitleEditor.Text, Content = NoteEditor.Text, LastModified = DateTime.Now };
                Notes.Add(newNote);
            }

            SearchBox.Text = "";
            NotesList.ItemsSource = null;
            NotesList.ItemsSource = Notes;

            TitleEditor.Text = "";
            NoteEditor.Text = "";
            ShowImage(null);
            SaveNotesToFile();
            RefreshTags();
        }

        private void BtnDeleteNote_Click(object? sender, RoutedEventArgs e)
        {
            if (NotesList.SelectedItem is Note s)
            {
                Notes.Remove(s);
                SaveNotesToFile();
                RefreshTags();
                TitleEditor.Text = "";
                NoteEditor.Text = "";
                ShowImage(null);
            }
        }

        private void NotesList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (NotesList.SelectedItem is Note s)
            {
                TitleEditor.Text = s.Title;
                NoteEditor.Text = s.Content;
                ShowImage(s.ImagePath);

                // РУЧНЕ ОНОВЛЕННЯ ДАТ
                TxtCreatedAt.Text = $"Створено: {s.CreatedAt:dd.MM.yyyy HH:mm}";
                TxtModifiedAt.Text = $"Змінено: {s.LastModified:dd.MM.yyyy HH:mm}";
                DatesPanel.IsVisible = true;
            }
            else
            {
                TitleEditor.Text = "";
                NoteEditor.Text = "";
                ShowImage(null);
                DatesPanel.IsVisible = false;
            }
        }

        private async void BtnAddImage_Click(object? sender, RoutedEventArgs e)
        {
            if (NotesList.SelectedItem is Note selectedNote)
            {
                var topLevel = TopLevel.GetTopLevel(this);
                if (topLevel == null) return;

                var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
                {
                    Title = "Виберіть зображення",
                    FileTypeFilter = new[] { FilePickerFileTypes.ImageAll }
                });

                if (files.Count > 0)
                {
                    var file = files[0];

                    if (!Directory.Exists(PhotosDirectory)) Directory.CreateDirectory(PhotosDirectory);

                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.Name);
                    string destPath = Path.Combine(PhotosDirectory, fileName);

                    using (var stream = await file.OpenReadAsync())
                    using (var fileStream = File.Create(destPath))
                    {
                        await stream.CopyToAsync(fileStream);
                    }

                    selectedNote.ImagePath = fileName;
                    ShowImage(fileName);
                    SaveNotesToFile();
                }
            }
            else
            {
                NewTagEntry.Watermark = "Спочатку виберіть нотатку!";
            }
        }

        private void ShowImage(string? fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                NoteImage.Source = null;
                return;
            }

            string fullPath = Path.Combine(PhotosDirectory, fileName);
            if (File.Exists(fullPath))
            {
                try
                {
                    using (var stream = File.OpenRead(fullPath))
                    {
                        NoteImage.Source = new Bitmap(stream);
                    }
                }
                catch { NoteImage.Source = null; }
            }
            else
            {
                NoteImage.Source = null;
            }
        }

        private void BtnRemoveImage_Click(object? sender, RoutedEventArgs e)
        {
            if (NotesList.SelectedItem is Note selectedNote)
            {
                selectedNote.ImagePath = null;
                ShowImage(null);
                SaveNotesToFile();
            }
        }

        private void SearchBox_KeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
        {
            string query = SearchBox.Text?.ToLower() ?? "";
            if (string.IsNullOrWhiteSpace(query))
            {
                NotesList.ItemsSource = Notes;
            }
            else
            {
                var filtered = Notes.Where(n =>
                    (n.Title?.ToLower().Contains(query) ?? false) ||
                    (n.Content?.ToLower().Contains(query) ?? false) ||
                    (n.Tags != null && n.Tags.Any(t => t.ToLower().Contains(query)))
                ).ToList();
                NotesList.ItemsSource = filtered;
            }
        }

        private void RefreshTags()
        {
            var tags = new HashSet<string>(LanguageManager.Instance.CommonTags);
            foreach (var n in Notes) if (n.Tags != null) foreach (var t in n.Tags) tags.Add(t);
            TagsCloud.ItemsSource = null;
            TagsCloud.ItemsSource = tags.OrderBy(t => t).ToList();
        }

        private void AddTag_Click(object? sender, RoutedEventArgs e)
        {
            if (NotesList.SelectedItem is Note selectedNote && !string.IsNullOrWhiteSpace(NewTagEntry.Text))
            {
                string t = NewTagEntry.Text.Trim();
                if (!t.StartsWith("#")) t = "#" + t;
                if (!selectedNote.Tags.Contains(t))
                {
                    selectedNote.Tags.Add(t);
                    NewTagEntry.Text = "";
                    SaveNotesToFile();
                    RefreshTags();
                }
            }
        }

        private void Tag_Click(object? sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.Content is string t)
            {
                SearchBox.Text = t;
                SearchBox_KeyUp(null, null!);
            }
        }

        private void SaveNotesToFile()
        {
            try
            {
                var dir = Path.GetDirectoryName(UserFilePath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir!);
                var opt = new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

                string jsonString = JsonSerializer.Serialize(Notes, opt);

                if (LanguageManager.Instance.CurrentSessionKey != null)
                {
                    string encryptedData = CryptoHelper.EncryptString(jsonString, LanguageManager.Instance.CurrentSessionKey);
                    File.WriteAllText(UserFilePath, encryptedData);
                }
            }
            catch { }
        }

        private void LoadNotesFromFile()
        {
            if (!File.Exists(UserFilePath)) return;
            try
            {
                string encryptedData = File.ReadAllText(UserFilePath);

                if (LanguageManager.Instance.CurrentSessionKey != null)
                {
                    string jsonString = CryptoHelper.DecryptString(encryptedData, LanguageManager.Instance.CurrentSessionKey);
                    var loaded = JsonSerializer.Deserialize<ObservableCollection<Note>>(jsonString);
                    if (loaded != null) { Notes.Clear(); foreach (var n in loaded) Notes.Add(n); }
                }
            }
            catch { }
        }

        private void BtnSettings_Click(object? sender, RoutedEventArgs e)
        {
            if (this.VisualRoot is MainWindow mainWin) mainWin.ShowSettings();
        }

        private void BtnRemoveTag_Click(object? sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is string tagToRemove)
            {
                if (NotesList.SelectedItem is Note selectedNote)
                {
                    selectedNote.Tags.Remove(tagToRemove);
                    SaveNotesToFile();
                    RefreshTags();
                }
            }
        }
    }
}