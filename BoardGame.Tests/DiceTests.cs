using BoardGame.Core;
namespace BoardGame.Tests;

[TestClass]
public class DiceTests
{

    [TestMethod]
    public void Constructor_MinIs1MaxIs6()
    {
        var dice = new Dice(1,6);

        Assert.AreEqual(1, dice.MinValue);
        Assert.AreEqual(6, dice.MaxValue);
    }

    [TestMethod]
    public void Roll_AlwaysInRange1To6()
    {
        var dice = new Dice(1,6);

        for (int i = 0; i < 1000; i++)
        {
            int value = dice.Roll();
            Assert.IsTrue(value >= 1 && value <= 6, $"Выпало {value}, а должно быть в [1, 6]");
        }
    }
}