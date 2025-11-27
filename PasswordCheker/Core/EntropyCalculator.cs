namespace PasswordCheker.Core
{
    public static class EntropyCalculator
    {
        /// <summary>
        /// Calculates the entropy of a password in bits
        /// H = L * log2(N), where L is the length and N is the power of the alphabet
        /// </summary>
        public static double CalculateEntropy(string password)
        {
            if (string.IsNullOrEmpty(password))
                return 0;

            int alphabetSize = CalculateAlphabetSize(password);
            
            return password.Length * Math.Log2(alphabetSize);
        }

        /// <summary>
        /// Determines the power of the alphabet based on the characters used
        /// </summary>
        private static int CalculateAlphabetSize(string password)
        {
            bool hasLower = false, hasUpper = false, hasDigit = false, hasSpecial = false;

            foreach (char c in password)
            {
                if (char.IsLower(c)) hasLower = true;
                else if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsDigit(c)) hasDigit = true;
                else hasSpecial = true;
            }

            int size = 0;
            if (hasLower) size += 26;
            if (hasUpper) size += 26; 
            if (hasDigit) size += 10;
            if (hasSpecial) size += 32;

            return size;
        }

        /// <summary>
        /// Converts entropy into a score between 0 and 100
        /// </summary>
        public static int EntropyToScore(double entropyBits)
        {
            return (int)Math.Clamp(entropyBits * 100 / 80, 0, 100);
        }

        /// <summary>
        /// Gets a text description of the entropy level
        /// </summary>
        public static string GetEntropyDescription(double entropyBits)
        {
            return entropyBits switch
            {
                < 28 => "Very low entropy - the password is easy to crack",
                < 36 => "Low entropy - vulnerable to attacks",
                < 60 => "Moderate entropy - acceptable resistance", 
                < 80 => "Высокая энтропия - хорошая стойкость",
                _ => "Very high entropy - excellent resistance"
            };
        }
    }
}
