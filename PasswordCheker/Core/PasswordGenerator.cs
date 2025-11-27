using System.Security.Cryptography;
using System.Text;

namespace PasswordCheker.Core
{
    public class PasswordGenerator
    {
        private const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
        private const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string Digits = "0123456789";
        private const string SpecialChars = "!@#$%^&*()_+-=[]{}|;:,.<>?";
        
        private readonly RandomNumberGenerator _rng;

        public PasswordGenerator()
        {
            _rng = RandomNumberGenerator.Create();
        }

        public string GenerateRandomPassword(int length = 12, bool useLower = true, bool useUpper = true, 
                                        bool useDigits = true, bool useSpecial = true)
        {
            if (length < 8) throw new ArgumentException("Password length must be at least 8 characters");
            
            var charSet = "";
            if (useLower) charSet += Lowercase;
            if (useUpper) charSet += Uppercase;
            if (useDigits) charSet += Digits;
            if (useSpecial) charSet += SpecialChars;
            
            if (string.IsNullOrEmpty(charSet))
                throw new ArgumentException("At least one character set must be selected");

            var result = new StringBuilder();
            
            // Гарантируем, что есть хотя бы по одному символу из каждого выбранного набора
            if (useLower) result.Append(GetRandomChar(Lowercase));
            if (useUpper) result.Append(GetRandomChar(Uppercase));
            if (useDigits) result.Append(GetRandomChar(Digits));
            if (useSpecial) result.Append(GetRandomChar(SpecialChars));
            
            // Заполняем оставшуюся длину случайными символами
            while (result.Length < length)
            {
                result.Append(GetRandomChar(charSet));
            }
            
            // Перемешиваем результат для случайного порядка
            return ShuffleString(result.ToString());
        }
        
        public string GeneratePassphrase(int wordCount = 4, string separator = "-")
        {
            // Простой список слов для демонстрации (в реальном проекте нужен большой словарь)
            string[] words = {
                "apple", "brave", "cloud", "dragon", "eagle", "flame", "globe", "heart",
                "ice", "jump", "king", "light", "moon", "night", "ocean", "peace",
                "quick", "river", "star", "tree", "unity", "vivid", "wind", "xray",
                "young", "zenith"
            };
            
            var selectedWords = new List<string>();
            for (int i = 0; i < wordCount; i++)
            {
                selectedWords.Add(GetRandomWord(words));
            }
            
            // Делаем первую букву заглавной и добавляем цифру
            var result = string.Join(separator, selectedWords);
            result = char.ToUpper(result[0]) + result.Substring(1) + "123";
            
            return result;
        }
        
        private char GetRandomChar(string charSet)
        {
            var randomIndex = GetRandomInt(charSet.Length);
            return charSet[randomIndex];
        }
        
        private string GetRandomWord(string[] words)
        {
            var randomIndex = GetRandomInt(words.Length);
            return words[randomIndex];
        }
        
        private int GetRandomInt(int maxValue)
        {
            var buffer = new byte[4];
            _rng.GetBytes(buffer);
            var randomValue = BitConverter.ToUInt32(buffer, 0);
            return (int)(randomValue % maxValue);
        }
        
        private string ShuffleString(string input)
        {
            var chars = input.ToCharArray();
            for (int i = chars.Length - 1; i > 0; i--)
            {
                var j = GetRandomInt(i + 1);
                (chars[i], chars[j]) = (chars[j], chars[i]);
            }
            return new string(chars);
        }
    }
}
