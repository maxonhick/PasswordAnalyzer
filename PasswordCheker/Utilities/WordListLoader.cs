namespace PasswordCheker.Utilities
{
    /// <summary>
    /// Class to load words from file
    /// </summary>
    public class WordListLoader
    {
        /// <summary>
        /// Load words from file
        /// </summary>
        /// <param name="filePath">Filepath of file with words</param>
        /// <returns>HashSet of words</returns>
        public static HashSet<string> LoadFromFile(string filePath)
        {
            var commonPasswords = new HashSet<string>();
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Warning: The dictionary file '{filePath}' was not found. Dictionary checking is disabled.");
                return commonPasswords;
            }

            try
            {
                foreach (var line in File.ReadLines(filePath))
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        commonPasswords.Add(line.Trim().ToLower());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Dictionary loading error: {ex.Message}");
            }

            return commonPasswords;
        }
    }
}
