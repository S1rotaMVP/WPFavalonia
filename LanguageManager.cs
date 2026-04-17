using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WPF
{
    public class LanguageManager : INotifyPropertyChanged
    {
        // Singleton - щоб мати доступ звідусіль
        public static LanguageManager Instance { get; } = new LanguageManager();

        private bool _isUkrainian = true;
        public bool IsUkrainian
        {
            get => _isUkrainian;
            set
            {
                _isUkrainian = value;
                OnPropertyChanged(string.Empty); // Оновлюємо всі властивості відразу
            }
        }

        
        public string MyNotes => IsUkrainian ? "МОЇ НОТАТКИ" : "MY NOTES";
        public string SearchWatermark => IsUkrainian ? "Пошук нотатки..." : "Search notes...";
        public string SaveNote => IsUkrainian ? "ЗБЕРЕГТИ НОТАТКУ" : "SAVE NOTE";
        public string TitleLabel => IsUkrainian ? "Назва:" : "Title:";
        public string TitleWatermark => IsUkrainian ? "Введіть заголовок..." : "Enter title...";
        public string NoteWatermark => IsUkrainian ? "Тут буде ваша нотатка..." : "Your note here...";
        public string SafeNotesHeader => IsUkrainian ? "БЕЗПЕЧНІ НОТАТКИ" : "SAFE NOTES";

        
        public string SettingsHeader => IsUkrainian ? "НАЛАШТУВАННЯ" : "SETTINGS";
        public string LanguageLabel => IsUkrainian ? "🌐 МОВА" : "🌐 LANGUAGE";
        public string ThemeLabel => IsUkrainian ? "🎨 ОФОРМЛЕННЯ" : "🎨 APPEARANCE";
        public string DarkThemeDesc => IsUkrainian ? "Світлий режим" : "White mode";
        public string AboutHeader => IsUkrainian ? "ПРО ПРОГРАМУ" : "ABOUT APP";

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
