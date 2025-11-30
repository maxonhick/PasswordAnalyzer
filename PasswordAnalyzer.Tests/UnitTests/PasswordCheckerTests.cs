using PasswordCheker.Core;
using PasswordCheker.Models;

[TestClass]
public class PasswordCheckerTests
{
    private PasswordChecker _checker;

    [TestInitialize]
    public void Setup()
    {
        File.WriteAllLines("test_common.txt", new[] { "password", "123456", "qwerty" });
        _checker = new PasswordChecker("test_common.txt");
    }

    [TestCleanup]
    public void Cleanup()
    {
        File.Delete("test_common.txt");
    }

    [TestMethod]
    public void CheckStrength_CommonPassword_ReturnsVeryWeak()
    {
        string commonPassword = "password";

        var result = _checker.CheckStrength(commonPassword);

        Assert.AreEqual(PasswordStrength.VeryWeak, result.Strength);
        Assert.Contains("found in the list", result.Feedback);
    }

    [TestMethod]
    public void CheckStrength_StrongPassword_ReturnsHighScore()
    {
        string strongPassword = "V3ry$tr0ngP@ssw0rd!";

        var result = _checker.CheckStrength(strongPassword);

        Assert.AreEqual(PasswordStrength.VeryStrong, result.Strength);
        Assert.IsGreaterThanOrEqualTo(60, result.Score);
    }

    [TestMethod]
    public void CheckStrength_MissingUppercase_ProvidesFeedback()
    {
        string password = "password123";

        var result = _checker.CheckStrength(password);

        Assert.Contains("Add capital letters", result.Feedback);
    }
}