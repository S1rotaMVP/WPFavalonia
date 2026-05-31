using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using SafeNotes.Models;
using SafeNotes.Services;

namespace SafeNotes.Views
{
    public partial class AuthView : UserControl
    {
        private bool _isLoginMode = true;
        private readonly string _userFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "user.json");

        public AuthView() { InitializeComponent(); this.DataContext = LanguageManager.Instance; }

        private void BtnSwitch_Click(object? sender, RoutedEventArgs e)
        {
            _isLoginMode = !_isLoginMode;
            TxtTitle.Text = _isLoginMode ? "Вхід" : "Реєстрація";
            BtnAction.Content = _isLoginMode ? "Увійти" : "Зареєструватися";
            ConfirmPasswordField.IsVisible = !_isLoginMode;
        }

        private void BtnAction_Click(object? sender, RoutedEventArgs e)
        {
            string email = EmailField.Text ?? "";
            string pass = PasswordField.Text ?? "";

            if (!Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@gmail\.com$")) { ErrorLabel.Text = "Тільки @gmail.com!"; return; }
            if (pass.Length < 6) { ErrorLabel.Text = "Мін. 6 символів!"; return; }

            // Отримуємо шлях до папки Data
            string dataFolder = Path.GetDirectoryName(_userFile)!;

            if (_isLoginMode)
            {
                if (File.Exists(_userFile))
                {
                    var user = JsonSerializer.Deserialize<User>(File.ReadAllText(_userFile));
                    if (user != null && user.Email == email)
                    {
                        // Перевіряємо хеш
                        string hashToVerify = CryptoHelper.HashPassword(pass, user.Salt);
                        if (hashToVerify == user.PasswordHash)
                        {
                            // Пароль вірний! Генеруємо ключ для розшифровки нотаток
                            LanguageManager.Instance.CurrentSessionKey = CryptoHelper.GenerateSessionKey(pass, user.Salt);
                            LoginSuccess(email);
                        }
                        else ErrorLabel.Text = "Невірно!";
                    }
                    else ErrorLabel.Text = "Невірно!";
                }
                else ErrorLabel.Text = "Користувача не знайдено!";
            }
            else
            {
                if (pass != ConfirmPasswordField.Text) { ErrorLabel.Text = "Паролі різні!"; return; }
                if (!Directory.Exists(dataFolder)) Directory.CreateDirectory(dataFolder);

                // РЕЄСТРАЦІЯ: Генеруємо сіль та хешуємо пароль
                string salt = CryptoHelper.GenerateSalt();
                string hash = CryptoHelper.HashPassword(pass, salt);

                File.WriteAllText(_userFile, JsonSerializer.Serialize(new User { Email = email, PasswordHash = hash, Salt = salt }));

                // Одразу генеруємо сесійний ключ для нотаток
                LanguageManager.Instance.CurrentSessionKey = CryptoHelper.GenerateSessionKey(pass, salt);
                LoginSuccess(email);
            }
        }

        private void LoginSuccess(string email)
        {
            LanguageManager.Instance.CurrentUserEmail = email; // Запам'ятали юзера
            if (this.VisualRoot is MainWindow mainWin) mainWin.ShowNotes();
        }
    }
}