using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace SafeNotes.Services
{
    public class BoolToLanguageConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool isUkrainian) return isUkrainian ? 0 : 1;
            return 0;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            // Якщо вибрано 0 (Українська) — повертаємо true
            // Якщо вибрано 1 (English) — повертаємо false
            if (value is int index)
            {
                return index == 0;
            }
            return true;
        }
    }
}