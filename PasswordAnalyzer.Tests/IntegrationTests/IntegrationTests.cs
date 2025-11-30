using PasswordCheker.Core;
using PasswordCheker.Models;

[TestClass]
public class IntegrationTests
{
    [TestMethod]
    public void CompleteWorkflow_GenerateAndAnalyze_ConsistentResults()
    {
        var generator = new PasswordGenerator();
        var checker = new PasswordChecker(Path.Combine("TestData", "test_passwords.txt"));

        string generatedPassword = generator.GenerateRandomPassword(12, true, true, true, true);

        var analysisResult = checker.CheckStrength(generatedPassword);

        Assert.IsFalse(string.IsNullOrEmpty(generatedPassword));
        Assert.IsGreaterThanOrEqualTo(60, analysisResult.Score, "Generated password should be strong");
        Assert.AreEqual(PasswordStrength.VeryStrong, analysisResult.Strength);
    }

    [TestMethod]
    public void PasswordFeedback_ProvidesUsefulSuggestions()
    {
        var checker = new PasswordChecker(Path.Combine("TestData", "test_passwords.txt"));

        var weakResult = checker.CheckStrength("abc"); 
        var mediumResult = checker.CheckStrength("Password123"); 

        
        Assert.IsGreaterThan(0, weakResult.Feedback.Length, "Should provide feedback for weak passwords");
        Assert.IsGreaterThan(0, mediumResult.Feedback.Length, "Should provide feedback for medium passwords");
    }
}