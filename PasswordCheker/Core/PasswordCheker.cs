using PasswordCheker.Models;
using PasswordCheker.Utilities;

namespace PasswordCheker.Core
{
    /// <summary>
    /// Main class with business logic
    /// </summary>
    public class PasswordChecker
    {
        /// <summary>
        /// List of common passwords
        /// </summary>
        private readonly HashSet<string> _commonPasswords;

        /// <summary>
        /// Initialize PasswordChecker class
        /// </summary>
        /// <param name="commonPasswordsFilePath">Path of file with common passwords</param>
        public PasswordChecker(string commonPasswordsFilePath)
        {
            _commonPasswords = WordListLoader.LoadFromFile(commonPasswordsFilePath);
        }

        /// <summary>
        /// Searching password strength
        /// </summary>
        /// <param name="password">Password to check</param>
        /// <returns>Instance of the class PasswordStrengthResult</returns>
        public PasswordStrengthResult CheckStrength(string password)
        {
            var result = new PasswordStrengthResult();

            if (string.IsNullOrEmpty(password))
            {
                result.Score = 0;
                result.Strength = PasswordStrength.VeryWeak;
                result.Feedback = "The password cannot be empty..";
                return result;
            }

            double entropyBits = EntropyCalculator.CalculateEntropy(password);
            result.Score = EntropyCalculator.EntropyToScore(entropyBits);

            if (_commonPasswords.Contains(password.ToLower()))
            {
                result.Feedback += "The password was found in the list of frequently hacked passwords. ";
                result.Strength = PasswordStrength.VeryWeak;
                result.Score = result.Score / 2;
                return result;
            }

            bool hasLower = false, hasUpper = false, hasDigit = false, hasSpecial = false;

            foreach (char c in password)
            {
                if (char.IsLower(c)) hasLower = true;
                else if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsDigit(c)) hasDigit = true;
                else hasSpecial = true;
            }

            if (!hasLower) result.Feedback += "Add lowercase letters. ";
            if (!hasUpper) result.Feedback += "Add capital letters. ";
            if (!hasDigit) result.Feedback += "Add the numbers. ";
            if (!hasSpecial) result.Feedback += "Add special characters (!@#$% etc.). ";

            // Convert entropy to a score from 0 to 100 (heuristically)
            // Entropy < 28 bits is considered very weak, and > 80 bits is considered very strong.
            result.Score = (int)Math.Clamp(entropyBits * 100 / 80, 0, 100);

            result.Strength = result.Score switch
            {
                < 20 => PasswordStrength.VeryWeak,
                < 40 => PasswordStrength.Weak,
                < 60 => PasswordStrength.Medium,
                < 80 => PasswordStrength.Strong,
                _ => PasswordStrength.VeryStrong
            };

            if (result.Score > 60)
            {
                result.Feedback = $"Entropy: {entropyBits:F1} bit. " + result.Feedback;
            }

            return result;
        }
    }
}
