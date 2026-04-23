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
        // ÿÎˇı ‰Ó Ô‡ÔÍË Á ÙÓÚÓ„‡Ù≥ˇÏË
        private string PhotosDirectory => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Photos");

        public NotesView()
        {
            InitializeComponent();
            this.DataContext = LanguageManager.Instance;

            LoadNotesFromFile();
            NotesList.ItemsSource = Notes;
            RefreshTags();
        }

        #region Œ—ÕŒ¬Õ¿ ÀŒ√≤ ¿ («¡≈–≈∆≈ÕÕﬂ/¬»ƒ¿À≈ÕÕﬂ)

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
            ShowImage(null); // Œ˜Ë˘‡∫ÏÓ Í‡ÚËÌÍÛ Ô≥ÒÎˇ Á·ÂÂÊÂÌÌˇ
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
                ShowImage(s.ImagePath); // œŒ ¿«”™ÃŒ ‘Œ“Œ œ–» ¬»¡Œ–≤
            }
            else
            {
                TitleEditor.Text = "";
                NoteEditor.Text = "";
                ShowImage(null);
            }
        }

        #endregion

        #region –Œ¡Œ“¿ « ‘Œ“Œ√–¿‘≤ﬂÃ» ??

        private async void BtnAddImage_Click(object? sender, RoutedEventArgs e)
        {
            if (NotesList.SelectedItem is Note selectedNote)
            {
                var topLevel = TopLevel.GetTopLevel(this);
                if (topLevel == null) return;

                // ¬≥‰ÍË‚‡∫ÏÓ ‚≥ÍÌÓ ‚Ë·ÓÛ Ù‡ÈÎÛ
                var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
                {
                    Title = "¬Ë·Â≥Ú¸ ÁÓ·‡ÊÂÌÌˇ",
                    FileTypeFilter = new[] { FilePickerFileTypes.ImageAll }
                });

                if (files.Count > 0)
                {
                    var file = files[0];

                    // —Ú‚Ó˛∫ÏÓ Ô‡ÔÍÛ Photos, ˇÍ˘Ó øø ÌÂÏ‡∫
                    if (!Directory.Exists(PhotosDirectory)) Directory.CreateDirectory(PhotosDirectory);

                    // –Ó·ËÏÓ ÛÌ≥Í‡Î¸ÌÂ ≥Ï'ˇ Ù‡ÈÎÛ (˘Ó· ÌÂ Á‡ÚÂÚË ÒÚ‡≥ ÙÓÚÍË)
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.Name);
                    string destPath = Path.Combine(PhotosDirectory, fileName);

                    //  ÓÔ≥˛∫ÏÓ Ù‡ÈÎ Û Ô‡ÔÍÛ ÔÓÂÍÚÛ
                    using (var stream = await file.OpenReadAsync())
                    using (var fileStream = File.Create(destPath))
                    {
                        await stream.CopyToAsync(fileStream);
                    }

                    // «·Â≥„‡∫ÏÓ Ì‡Á‚Û Ù‡ÈÎÛ ‚ ÌÓÚ‡ÚÍÛ
                    selectedNote.ImagePath = fileName;
                    ShowImage(fileName);
                    SaveNotesToFile();
                }
            }
            else
            {
                NewTagEntry.Watermark = "—ÔÓ˜‡ÚÍÛ ‚Ë·Â≥Ú¸ ÌÓÚ‡ÚÍÛ!";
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
                    // «‡‚‡ÌÚ‡ÊÛ∫ÏÓ ·≥ÚÏ‡Ô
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

        #endregion

        #region œŒÿ”  “¿ “≈√»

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

        #endregion

        #region —»—“≈ÃÕ≤ ‘”Õ ÷≤Ø (FILE IO)

        private void SaveNotesToFile()
        {
            try
            {
                var dir = Path.GetDirectoryName(UserFilePath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir!);
                var opt = new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
                File.WriteAllText(UserFilePath, JsonSerializer.Serialize(Notes, opt));
            }
            catch { }
        }

        private void LoadNotesFromFile()
        {
            if (!File.Exists(UserFilePath)) return;
            try
            {
                var loaded = JsonSerializer.Deserialize<ObservableCollection<Note>>(File.ReadAllText(UserFilePath));
                if (loaded != null) { Notes.Clear(); foreach (var n in loaded) Notes.Add(n); }
            }
            catch { }
        }

        private void BtnSettings_Click(object? sender, RoutedEventArgs e)
        {
            if (this.VisualRoot is MainWindow mainWin) mainWin.ShowSettings();
        }

        #endregion

        #region ‘Œ–Ã¿“”¬¿ÕÕﬂ “≈ —“”

        private void BtnBold_Click(object? sender, RoutedEventArgs e) =>
            NoteEditor.FontWeight = NoteEditor.FontWeight == Avalonia.Media.FontWeight.Bold ? Avalonia.Media.FontWeight.Normal : Avalonia.Media.FontWeight.Bold;

        private void BtnItalic_Click(object? sender, RoutedEventArgs e) =>
            NoteEditor.FontStyle = NoteEditor.FontStyle == Avalonia.Media.FontStyle.Italic ? Avalonia.Media.FontStyle.Normal : Avalonia.Media.FontStyle.Italic;

        private void BtnUnderline_Click(object? sender, RoutedEventArgs e) { }

        #endregion
    }
}