using System;
using System.IO;
using System.Security.Cryptography;

namespace SafeNotes.Services
{
    public static class CryptoHelper
    {
<<<<<<< HEAD
=======
        // 1. Генеруємо унікальну Salt для посилення хешу
>>>>>>> Implemented core security and UI enhancements. Added PBKDF2 password hashing and AES-256 encryption to secure user data and notes. Replaced legacy emojis with scalable vector icons, implemented individual tag deletion, and integrated dynamic creation and modification timestamps. Resolved missing directory bugs during registration and stabilized the overall MVVM UI bindings.
        public static string GenerateSalt()
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            return Convert.ToBase64String(salt);
        }

<<<<<<< HEAD
=======
        // 2. Хешуємо пароль (PBKDF2) для безпечного збереження
>>>>>>> Implemented core security and UI enhancements. Added PBKDF2 password hashing and AES-256 encryption to secure user data and notes. Replaced legacy emojis with scalable vector icons, implemented individual tag deletion, and integrated dynamic creation and modification timestamps. Resolved missing directory bugs during registration and stabilized the overall MVVM UI bindings.
        public static string HashPassword(string password, string salt)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, Convert.FromBase64String(salt), 100000, HashAlgorithmName.SHA256))
            {
                return Convert.ToBase64String(pbkdf2.GetBytes(32));
            }
        }

<<<<<<< HEAD
=======
        // 3. Генеруємо AES-ключ із пароля під час входу 
>>>>>>> Implemented core security and UI enhancements. Added PBKDF2 password hashing and AES-256 encryption to secure user data and notes. Replaced legacy emojis with scalable vector icons, implemented individual tag deletion, and integrated dynamic creation and modification timestamps. Resolved missing directory bugs during registration and stabilized the overall MVVM UI bindings.
        public static byte[] GenerateSessionKey(string password, string salt)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, Convert.FromBase64String(salt), 100000, HashAlgorithmName.SHA256))
            {
<<<<<<< HEAD
                return pbkdf2.GetBytes(32);
            }
        }

=======
                return pbkdf2.GetBytes(32); // 256-бітний ключ для AES
            }
        }

        // 4. Шифруємо текст (наш JSON)
>>>>>>> Implemented core security and UI enhancements. Added PBKDF2 password hashing and AES-256 encryption to secure user data and notes. Replaced legacy emojis with scalable vector icons, implemented individual tag deletion, and integrated dynamic creation and modification timestamps. Resolved missing directory bugs during registration and stabilized the overall MVVM UI bindings.
        public static string EncryptString(string plainText, byte[] key)
        {
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = key;
                aesAlg.GenerateIV();
                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msEncrypt = new MemoryStream())
                {
<<<<<<< HEAD
                    msEncrypt.Write(aesAlg.IV, 0, aesAlg.IV.Length);
=======
                    msEncrypt.Write(aesAlg.IV, 0, aesAlg.IV.Length); // Записуємо вектор ініціалізації на початок
>>>>>>> Implemented core security and UI enhancements. Added PBKDF2 password hashing and AES-256 encryption to secure user data and notes. Replaced legacy emojis with scalable vector icons, implemented individual tag deletion, and integrated dynamic creation and modification timestamps. Resolved missing directory bugs during registration and stabilized the overall MVVM UI bindings.
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                    {
                        swEncrypt.Write(plainText);
                    }
                    return Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
        }

<<<<<<< HEAD
=======
        // 5. Розшифровуємо текст
>>>>>>> Implemented core security and UI enhancements. Added PBKDF2 password hashing and AES-256 encryption to secure user data and notes. Replaced legacy emojis with scalable vector icons, implemented individual tag deletion, and integrated dynamic creation and modification timestamps. Resolved missing directory bugs during registration and stabilized the overall MVVM UI bindings.
        public static string DecryptString(string cipherText, byte[] key)
        {
            byte[] fullCipher = Convert.FromBase64String(cipherText);
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = key;
                byte[] iv = new byte[16];
<<<<<<< HEAD
                Array.Copy(fullCipher, 0, iv, 0, iv.Length);
=======
                Array.Copy(fullCipher, 0, iv, 0, iv.Length); // Витягуємо вектор ініціалізації
>>>>>>> Implemented core security and UI enhancements. Added PBKDF2 password hashing and AES-256 encryption to secure user data and notes. Replaced legacy emojis with scalable vector icons, implemented individual tag deletion, and integrated dynamic creation and modification timestamps. Resolved missing directory bugs during registration and stabilized the overall MVVM UI bindings.
                aesAlg.IV = iv;

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msDecrypt = new MemoryStream(fullCipher, iv.Length, fullCipher.Length - iv.Length))
                using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                {
                    return srDecrypt.ReadToEnd();
                }
            }
        }
    }
}