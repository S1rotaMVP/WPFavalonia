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

        // --- ТІ САМІ ЗМІННІ ДЛЯ ТЕГІВ ---
        private string DeletedTagsFilePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", $"{LanguageManager.Instance.CurrentUserEmail}_deleted_tags.json");
        private List<string> _deletedCommonTags = new List<string>();
        // --------------------------------

        private bool _isSettingNewPin = true;

        public NotesView()
        {
            InitializeComponent();
            this.DataContext = LanguageManager.Instance;

            LoadDeletedTags(); // Завантажуємо пам'ять про видалені теги
            LoadNotesFromFile();
            RefreshNotesList();
            RefreshTags();
        }

        // Завантаження видалених тегів
        private void LoadDeletedTags()
        {
            if (File.Exists(DeletedTagsFilePath))
            {
                try
                {
                    string json = File.ReadAllText(DeletedTagsFilePath);
                    _deletedCommonTags = JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
                }
                catch { }
            }
        }

        private string HashPin(string pin) => CryptoHelper.HashPassword(pin, "VXpoTlVfU2FmZU5vdGVzX1BpblNhbHQ=");

        private void RefreshNotesList()
        {
            string query = SearchBox.Text?.ToLower() ?? "";

            var filtered = Notes.Where(n =>
                (string.IsNullOrWhiteSpace(query)) ||
                (n.Title?.ToLower().Contains(query) ?? false) ||
                (n.Content?.ToLower().Contains(query) ?? false) ||
                (n.Tags != null && n.Tags.Any(t => t.ToLower().Contains(query)))
            );

            var sorted = filtered
                .OrderByDescending(n => n.IsPinned)
                .ThenByDescending(n => n.LastModified)
                .ToList();

            var currentSelection = NotesList.SelectedItem as Note;

            NotesList.ItemsSource = null;
            NotesList.ItemsSource = sorted;

            if (currentSelection != null && sorted.Contains(currentSelection))
            {
                NotesList.SelectedItem = currentSelection;
            }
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
            RefreshNotesList();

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
                RefreshNotesList();
            }
        }

        private void NotesList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (NotesList.SelectedItem is Note s)
            {
                TitleEditor.Text = s.Title;
                NoteEditor.Text = s.Content;
                ShowImage(s.ImagePath);

                TxtCreatedAt.Text = $"Створено: {s.CreatedAt:dd.MM.yyyy HH:mm}";
                TxtModifiedAt.Text = $"Змінено: {s.LastModified:dd.MM.yyyy HH:mm}";

                bool isLocked = !string.IsNullOrEmpty(s.PinHash);

                BtnLockNote.Background = isLocked ? Avalonia.Media.Brushes.DarkRed : Avalonia.Media.Brushes.Transparent;
                BtnLockNote.Foreground = isLocked ? Avalonia.Media.Brushes.White : Avalonia.Media.Brushes.Black;

                BtnPinNote.Background = s.IsPinned ? Avalonia.Media.Brushes.DarkGoldenrod : Avalonia.Media.Brushes.Transparent;
                BtnPinNote.Foreground = s.IsPinned ? Avalonia.Media.Brushes.White : Avalonia.Media.Brushes.Black;

                if (isLocked)
                {
                    NoteContentPanel.IsVisible = false;
                    PinUnlockPanel.IsVisible = true;
                    PinUnlockBox.Text = "";
                    PinUnlockError.IsVisible = false;

                    BtnSaveNote.IsEnabled = false;
                    BtnDeleteNote.IsEnabled = false;
                    BtnAddImage.IsEnabled = false;
                    TagsPanel.IsVisible = false;
                    DatesPanel.IsVisible = false;
                }
                else
                {
                    NoteContentPanel.IsVisible = true;
                    PinUnlockPanel.IsVisible = false;

                    BtnSaveNote.IsEnabled = true;
                    BtnDeleteNote.IsEnabled = true;
                    BtnAddImage.IsEnabled = true;
                    TagsPanel.IsVisible = true;
                    DatesPanel.IsVisible = true;
                }
            }
            else
            {
                TitleEditor.Text = "";
                NoteEditor.Text = "";
                ShowImage(null);
                DatesPanel.IsVisible = false;

                NoteContentPanel.IsVisible = true;
                PinUnlockPanel.IsVisible = false;
                BtnSaveNote.IsEnabled = true;

                TagsPanel.IsVisible = true;

                BtnLockNote.Background = Avalonia.Media.Brushes.Transparent;
                BtnLockNote.Foreground = Avalonia.Media.Brushes.Black;
                BtnPinNote.Background = Avalonia.Media.Brushes.Transparent;
                BtnPinNote.Foreground = Avalonia.Media.Brushes.Black;
            }
        }

        private void BtnLockNote_Click(object? sender, RoutedEventArgs e)
        {
            if (NotesList.SelectedItem is Note selectedNote)
            {
                PinSetupBox.Text = "";
                PinSetupError.IsVisible = false;

                if (string.IsNullOrEmpty(selectedNote.PinHash))
                {
                    _isSettingNewPin = true;
                    PinSetupTitle.Text = "Встановіть новий ПІН-код";
                }
                else
                {
                    _isSettingNewPin = false;
                    PinSetupTitle.Text = "Введіть ПІН для зняття";
                }

                PinSetupOverlay.IsVisible = true;
            }
        }

        private void BtnCancelPinSetup_Click(object? sender, RoutedEventArgs e)
        {
            PinSetupOverlay.IsVisible = false;
        }

        private void BtnConfirmPinSetup_Click(object? sender, RoutedEventArgs e)
        {
            if (NotesList.SelectedItem is Note selectedNote)
            {
                string inputPin = PinSetupBox.Text ?? "";
                if (inputPin.Length < 4)
                {
                    PinSetupError.Text = "ПІН має бути 4 цифри!";
                    PinSetupError.IsVisible = true;
                    return;
                }

                if (_isSettingNewPin)
                {
                    selectedNote.PinHash = HashPin(inputPin);
                    PinSetupOverlay.IsVisible = false;
                    SaveNotesToFile();

                    var temp = NotesList.SelectedItem;
                    NotesList.SelectedItem = null;
                    NotesList.SelectedItem = temp;
                }
                else
                {
                    if (HashPin(inputPin) == selectedNote.PinHash)
                    {
                        selectedNote.PinHash = null;
                        PinSetupOverlay.IsVisible = false;
                        SaveNotesToFile();

                        var temp = NotesList.SelectedItem;
                        NotesList.SelectedItem = null;
                        NotesList.SelectedItem = temp;
                    }
                    else
                    {
                        PinSetupError.Text = "Невірний ПІН-код!";
                        PinSetupError.IsVisible = true;
                    }
                }
            }
        }

        private void BtnUnlockNote_Click(object? sender, RoutedEventArgs e)
        {
            if (NotesList.SelectedItem is Note selectedNote)
            {
                if (HashPin(PinUnlockBox.Text ?? "") == selectedNote.PinHash)
                {
                    NoteContentPanel.IsVisible = true;
                    PinUnlockPanel.IsVisible = false;

                    BtnSaveNote.IsEnabled = true;
                    BtnDeleteNote.IsEnabled = true;
                    BtnAddImage.IsEnabled = true;
                    TagsPanel.IsVisible = true;
                    DatesPanel.IsVisible = true;
                }
                else
                {
                    PinUnlockError.IsVisible = true;
                }
            }
        }

        private void BtnPinNote_Click(object? sender, RoutedEventArgs e)
        {
            if (NotesList.SelectedItem is Note selectedNote)
            {
                selectedNote.IsPinned = !selectedNote.IsPinned;

                BtnPinNote.Background = selectedNote.IsPinned
                    ? Avalonia.Media.Brushes.DarkGoldenrod
                    : Avalonia.Media.Brushes.Transparent;

                BtnPinNote.Foreground = selectedNote.IsPinned
                    ? Avalonia.Media.Brushes.White
                    : Avalonia.Media.Brushes.Black;

                SaveNotesToFile();
                RefreshNotesList();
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
            RefreshNotesList();
        }

        private void RefreshTags()
        {
            var tags = new HashSet<string>();

            foreach (var t in LanguageManager.Instance.CommonTags)
            {
                if (!_deletedCommonTags.Contains(t))
                {
                    tags.Add(t);
                }
            }

            foreach (var n in Notes)
            {
                if (n.Tags != null)
                {
                    foreach (var t in n.Tags) tags.Add(t);
                }
            }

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
                RefreshNotesList();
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
                if (!_deletedCommonTags.Contains(tagToRemove))
                {
                    _deletedCommonTags.Add(tagToRemove);
                    File.WriteAllText(DeletedTagsFilePath, JsonSerializer.Serialize(_deletedCommonTags));
                }

                if (NotesList.SelectedItem is Note selectedNote)
                {
                    if (selectedNote.Tags != null && selectedNote.Tags.Contains(tagToRemove))
                    {
                        selectedNote.Tags.Remove(tagToRemove);
                        SaveNotesToFile();
                    }
                }

                RefreshTags();
                RefreshNotesList();
            }
        }
        private async void MenuImport_Click(object? sender, RoutedEventArgs e)
        {
            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null) return;

            var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Імпорт нотатки з текстового файлу",
                AllowMultiple = false,
                FileTypeFilter = new[] { new FilePickerFileType("Text Files") { Patterns = new[] { "*.txt" } } }
            });

            if (files.Count > 0)
            {
                var file = files[0];
                using (var stream = await file.OpenReadAsync())
                using (var reader = new StreamReader(stream))
                {
                    string content = await reader.ReadToEndAsync();

                    var newNote = new Note
                    {
                        Title = file.Name.Replace(".txt", ""), // Назва файлу стає заголовком
                        Content = content,
                        LastModified = DateTime.Now
                    };

                    Notes.Add(newNote);
                    SaveNotesToFile();
                    RefreshNotesList();
                }
            }
        }

        private async void MenuExport_Click(object? sender, RoutedEventArgs e)
        {
            if (NotesList.SelectedItem is Note selectedNote)
            {
                // СЕКЮРНІСТЬ: Якщо нотатка під ПІНом і вона зараз закрита - блокуємо експорт!
                if (!string.IsNullOrEmpty(selectedNote.PinHash) && PinUnlockPanel.IsVisible)
                {
                    return;
                }

                var topLevel = TopLevel.GetTopLevel(this);
                if (topLevel == null) return;

                var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
                {
                    Title = "Експорт нотатки",
                    DefaultExtension = ".txt",
                    SuggestedFileName = string.IsNullOrWhiteSpace(selectedNote.Title) ? "MyNote" : selectedNote.Title,
                    FileTypeChoices = new[] { new FilePickerFileType("Text Files") { Patterns = new[] { "*.txt" } } }
                });

                if (file != null)
                {
                    using (var stream = await file.OpenWriteAsync())
                    using (var writer = new StreamWriter(stream))
                    {
                        await writer.WriteLineAsync($"Назва: {selectedNote.Title}");
                        await writer.WriteLineAsync($"Створено: {selectedNote.CreatedAt:dd.MM.yyyy HH:mm}");
                        await writer.WriteLineAsync("-----------------------------------------");
                        await writer.WriteLineAsync(selectedNote.Content);
                    }
                }
            }
        }
    }
}