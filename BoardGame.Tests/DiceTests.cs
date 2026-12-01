using BoardGame.Core;
namespace BoardGame.Tests;

[TestClass]
public class DiceTests
{

    [TestMethod]
    public void Constructor_DefaultValues_MinIs1MaxIs6()
    {
        var dice = new Dice();

        Assert.AreEqual(1, dice.MinValue);
        Assert.AreEqual(6, dice.MaxValue);
    }

    [TestMethod]
    public void Constructor_MinLessThanOne_Throws()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Dice(minValue: 0, maxValue: 6));
    }

    [TestMethod]
    public void Constructor_MaxLessThanMin_Throws()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Dice(minValue: 6, maxValue: 3));
    }

    [TestMethod]
    public void Roll_DefaultDice_AlwaysInRange1To6()
    {
        var dice = new Dice();

        for (int i = 0; i < 1000; i++)
        {
            int value = dice.Roll();
            Assert.IsTrue(value >= 1 && value <= 6, $"Выпало {value}, а должно быть в [1, 6]");
        }
    }
}