using PasswordCheker.Core;

[TestClass]
public class PasswordGeneratorTests
{
    private PasswordGenerator _generator;

    [TestInitialize]
    public void Setup()
    {
        _generator = new PasswordGenerator();
    }

    [TestMethod]
    public void GenerateRandomPassword_IncludesAllSelectedCharacterSets()
    {
        string result = _generator.GenerateRandomPassword(15, true, true, true, true);

        Assert.IsTrue(result.Any(char.IsLower), "Should contain lowercase");
        Assert.IsTrue(result.Any(char.IsUpper), "Should contain uppercase");
        Assert.IsTrue(result.Any(char.IsDigit), "Should contain digits");
        Assert.IsTrue(result.Any(c => !char.IsLetterOrDigit(c)), "Should contain special chars");
    }

    [TestMethod]
    [DataRow(8)]
    [DataRow(16)]
    [DataRow(32)]
    public void GenerateRandomPassword_DifferentLengths_ReturnsCorrectLength(int length)
    {
        string result = _generator.GenerateRandomPassword(length);

        Assert.AreEqual(length, result.Length);
    }

    [TestMethod]
    public void GenerateRandomPassword_OnlyDigits_ContainsOnlyDigits()
    {
        string result = _generator.GenerateRandomPassword(10, false, false, true, false);

        Assert.IsTrue(result.All(char.IsDigit));
    }

    [TestMethod]
    public void GenerateRandomPassword_NoCharacterSets_ThrowsException()
    {
        Assert.ThrowsExactly<ArgumentException>(
            () => _generator.GenerateRandomPassword(10, false, false, false, false)
        );
    }

    [TestMethod]
    public void GenerateRandomPassword_TooShort_ThrowsException()
    {
        Assert.ThrowsExactly<ArgumentException>(
            () => _generator.GenerateRandomPassword(5)
        );
    }

    [TestMethod]
    public void GeneratePassphrase_ValidWordCount_ReturnsValidPhrase()
    {
        int wordCount = 4;

        string result = _generator.GeneratePassphrase(wordCount);

        Assert.IsNotNull(result);
        Assert.IsGreaterThan(0, result.Length);
        Assert.Contains("-", result);
    }
}