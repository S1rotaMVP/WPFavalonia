using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SafeNotes.Models
{
    public class Note : INotifyPropertyChanged
    {
        private string _title = "";
        private string _content = "";
        private ObservableCollection<string> _tags = new ObservableCollection<string>();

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

        public ObservableCollection<string> Tags
        {
            get => _tags;
            set { _tags = value; OnPropertyChanged(); }
        }

        public string? ImagePath { get; set; }
        public DateTime LastModified { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // НОВЕ ПОЛЕ: Хеш ПІН-коду для блокування окремої нотатки
        public string? PinHash { get; set; }

        private bool _isPinned;
        public bool IsPinned
        {
            get => _isPinned;
            set { _isPinned = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}