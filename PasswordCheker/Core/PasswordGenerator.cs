using System.Security.Cryptography;
using System.Text;

namespace PasswordCheker.Core
{
    /// <summary>
    /// Class to generate passwordor passphrase
    /// </summary>
    public class PasswordGenerator
    {
        /// <summary>
        /// Different alphabets
        /// </summary>
        private const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
        private const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string Digits = "0123456789";
        private const string SpecialChars = "!@#$%^&*()_+-=[]{}|;:,.<>?";
        
        /// <summary>
        /// Generator of random numbers
        /// </summary>
        private readonly RandomNumberGenerator _rng;

        /// <summary>
        /// Initialise PasswordGenerator class
        /// </summary>
        public PasswordGenerator()
        {
            _rng = RandomNumberGenerator.Create();
        }

        /// <summary>
        /// Generate random password
        /// </summary>
        /// <param name="length">Length of new password</param>
        /// <param name="useLower">The presence of lowercase letters in password</param>
        /// <param name="useUpper">The presence of uppercase letters in password</param>
        /// <param name="useDigits">The presence of digits in password</param>
        /// <param name="useSpecial">The presence of speial symbols in password</param>
        /// <returns>A new random password</returns>
        /// <exception cref="ArgumentException">The minimum password length is 8 characters</exception>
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
            
            if (useLower) result.Append(GetRandomChar(Lowercase));
            if (useUpper) result.Append(GetRandomChar(Uppercase));
            if (useDigits) result.Append(GetRandomChar(Digits));
            if (useSpecial) result.Append(GetRandomChar(SpecialChars));
            
            while (result.Length < length)
            {
                result.Append(GetRandomChar(charSet));
            }
            
            return ShuffleString(result.ToString());
        }
        
        /// <summary>
        /// Generate random passphrase
        /// </summary>
        /// <param name="wordCount">Count of words in passphrase</param>
        /// <param name="separator">Separator between words</param>
        /// <returns>A new passphrase</returns>
        public string GeneratePassphrase(int wordCount = 4, string separator = "-")
        {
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
            
            var result = string.Join(separator, selectedWords);
            result = char.ToUpper(result[0]) + result.Substring(1) + RandomNumberGenerator.GetInt32(10).ToString() +
                RandomNumberGenerator.GetInt32(10).ToString() + RandomNumberGenerator.GetInt32(10).ToString();
            
            return result;
        }
        
        /// <summary>
        /// Get random letter from list
        /// </summary>
        /// <param name="charSet">List of letters</param>
        /// <returns>A random letter</returns>
        private char GetRandomChar(string charSet)
        {
            var randomIndex = GetRandomInt(charSet.Length);
            return charSet[randomIndex];
        }
        
        /// <summary>
        /// Get random word from list
        /// </summary>
        /// <param name="words">List of words</param>
        /// <returns>A random word</returns>
        private string GetRandomWord(string[] words)
        {
            var randomIndex = GetRandomInt(words.Length);
            return words[randomIndex];
        }

        /// <summary>
        /// Generate random integer number
        /// </summary>
        /// <param name="maxValue">The maximum value of a number</param>
        /// <returns>Random number</returns>
        private int GetRandomInt(int maxValue)
        {
            var buffer = new byte[4];
            _rng.GetBytes(buffer);
            var randomValue = BitConverter.ToUInt32(buffer, 0);
            return (int)(randomValue % maxValue);
        }

        /// <summary>
        /// Random letter order change in word
        /// </summary>
        /// <param name="input">Word to change order of letters</param>
        /// <returns></returns>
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
