using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace SafeNotes.Services
{
    public class LanguageManager : INotifyPropertyChanged
    {
        private static LanguageManager? _instance;
        public static LanguageManager Instance => _instance ??= new LanguageManager();

        private bool _isUkrainian = true;
        private bool _isDarkMode = true;
        public string CurrentUserEmail { get; set; } = "guest"; // Хто зараз у системі
        public byte[]? CurrentSessionKey { get; set; } // Ключ для шифрування поточної сесії

        public byte[]? CurrentSessionKey { get; set; }

        private readonly string _configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "config.json");

        public bool IsUkrainian { get => _isUkrainian; set { if (_isUkrainian != value) { _isUkrainian = value; UpdateAll(); } } }
        public bool IsDarkMode { get => _isDarkMode; set { if (_isDarkMode != value) { _isDarkMode = value; UpdateAll(); } } }

         public List<string> CommonTags { get; } = new List<string>
         {
               "#важливо", "#паролі", "#навчання", "#ідеї", "#робота", "#особисте",
               "#плани", "#дати", "#чеки", "#код", "#рецепти", "#книги", "#фільми",
               "#зустрічі", "#терміново", "#архів", "#покупки", "#спорт", "#здоров'я",
               "#проекти", "#дизайн", "#фінанси", "#подорожі", "#сім'я", "#друзі",
               "#нотатки", "#нагадування", "#софт", "#харчування", "#відпочинок"
         };

        public string MainBg => IsDarkMode ? "#1a1a1a" : "#f5f5f5";
        public string CardBg => IsDarkMode ? "#2b2b2b" : "#ffffff";
        public string TextColor => IsDarkMode ? "#FFFFFF" : "#000000";
        public string AccentColor => IsDarkMode ? "#DAA502" : "#005a9e";

        public string SettingsHeader => IsUkrainian ? "НАЛАШТУВАННЯ" : "SETTINGS";
        public string ThemeLabel => IsUkrainian ? "Темна тема" : "Dark Theme";
        public string DarkThemeDesc => IsUkrainian ? "Використовувати темні кольори" : "Use dark colors for UI";
        public string LanguageLabel => IsUkrainian ? "Мова додатку" : "App Language";
        public string SafeNotesHeader => IsUkrainian ? "БЕЗПЕЧНІ НОТАТКИ" : "SAFE NOTES";
        public string MyNotes => IsUkrainian ? "МОЇ НОТАТКИ" : "MY NOTES";
        public string SearchWatermark => IsUkrainian ? "Пошук нотатки..." : "Search notes...";
        public string SaveNote => IsUkrainian ? "ЗБЕРЕГТИ НОТАТКУ" : "SAVE NOTE";
        public string TitleLabel => IsUkrainian ? "Назва:" : "Title:";
        public string TitleWatermark => IsUkrainian ? "Введіть заголовок..." : "Enter title...";
        public string NoteWatermark => IsUkrainian ? "Ваш текст тут..." : "Your text here...";
        public string LogoutBtnText => IsUkrainian ? "ВИЙТИ З АКАУНТУ" : "LOGOUT";

        private LanguageManager() { LoadSettings(); }
        private void UpdateAll() { OnPropertyChanged(null); SaveSettings(); }
        private void SaveSettings() { try { var data = new { IsUkrainian, IsDarkMode }; File.WriteAllText(_configPath, JsonSerializer.Serialize(data)); } catch { } }
        private void LoadSettings() { if (!File.Exists(_configPath)) return; try { var json = File.ReadAllText(_configPath); using var doc = JsonDocument.Parse(json); _isUkrainian = doc.RootElement.GetProperty("IsUkrainian").GetBoolean(); _isDarkMode = doc.RootElement.GetProperty("IsDarkMode").GetBoolean(); } catch { } }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}