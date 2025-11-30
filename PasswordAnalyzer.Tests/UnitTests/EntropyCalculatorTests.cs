using PasswordCheker.Core;

[TestClass]
public class EntropyCalculatorTests
{
    [TestMethod]
    [DataRow("", 0)]
    [DataRow("a", 4.7)]
    [DataRow("password", 37.6)]
    [DataRow("P@ssw0rd!", 57.9)]
    public void CalculateEntropy_VariousPasswords_ReturnsExpected(string password, double expected)
    {
        double result = EntropyCalculator.CalculateEntropy(password);

        Assert.AreEqual(expected, result, 0.1); 
    }

    [TestMethod]
    public void EntropyToScore_VeryLowEntropy_ReturnsLowScore()
    {
        int score = EntropyCalculator.EntropyToScore(10);

        Assert.IsLessThan(20, score);
    }

    [TestMethod]
    public void EntropyToScore_VeryHighEntropy_ReturnsHighScore()
    {
        int score = EntropyCalculator.EntropyToScore(100);

        Assert.AreEqual(100, score);
    }

    [TestMethod]
    public void EntropyToScore_OutOfRange_ClampedToBounds()
    {
        Assert.AreEqual(0, EntropyCalculator.EntropyToScore(-10));
        Assert.AreEqual(100, EntropyCalculator.EntropyToScore(200));
    }
}