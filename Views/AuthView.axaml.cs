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
            BtnGeneratePassword.IsVisible = !_isLoginMode;
        }

        private void BtnAction_Click(object? sender, RoutedEventArgs e)
        {
            string email = EmailField.Text ?? "";
            string pass = PasswordField.Text ?? "";

            if (!Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@gmail\.com$")) { ErrorLabel.Text = "Тільки @gmail.com!"; return; }
            if (pass.Length < 6) { ErrorLabel.Text = "Мін. 6 символів!"; return; }

            string dataFolder = Path.GetDirectoryName(_userFile)!;

            if (_isLoginMode)
            {
                if (File.Exists(_userFile))
                {
                    var user = JsonSerializer.Deserialize<User>(File.ReadAllText(_userFile));
                    if (user != null && user.Email == email)
                    {
                        string hashToVerify = CryptoHelper.HashPassword(pass, user.Salt);
                        if (hashToVerify == user.PasswordHash)
                        {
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

                string salt = CryptoHelper.GenerateSalt();
                string hash = CryptoHelper.HashPassword(pass, salt);

                File.WriteAllText(_userFile, JsonSerializer.Serialize(new User { Email = email, PasswordHash = hash, Salt = salt }));

                LanguageManager.Instance.CurrentSessionKey = CryptoHelper.GenerateSessionKey(pass, salt);
                LoginSuccess(email);
            }
        }

        private void LoginSuccess(string email)
        {
            LanguageManager.Instance.CurrentUserEmail = email;
            if (this.VisualRoot is MainWindow mainWin)
            {
                mainWin.StartInactivityTimer(); // ВМИКАЄМО ТАЙМЕР ПІСЛЯ ВХОДУ
                mainWin.ShowNotes();
            }
        }

        private void BtnGeneratePassword_Click(object? sender, RoutedEventArgs e)
        {
            string newPass = CryptoHelper.GenerateStrongPassword(12);
            PasswordField.Text = newPass;
            ConfirmPasswordField.Text = newPass;
            // Робимо пароль видимим, щоб користувач міг його записати
            PasswordField.PasswordChar = '\0';
            ConfirmPasswordField.PasswordChar = '\0';
        }
    }
}