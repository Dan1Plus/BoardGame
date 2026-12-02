using BoardGame;
using BoardGame.Core;
namespace BoardGame.Tests;

[TestClass]
[DoNotParallelize]
public class ConsoleMenuTests
{
    [TestMethod]
    public void ShowMainMenu_ValidInput_ReturnsChoice()
    {
        Console.SetIn(new StringReader("2\n"));

        var menu = new ConsoleMenu();

        int result = menu.ShowMainMenu();

        Assert.AreEqual(2, result);
    }

    [TestMethod]
    public void ShowMainMenu_InvalidInputThenValid_ReturnsChoice()
    {
        Console.SetIn(new StringReader("abc\n5\n1\n"));

        var menu = new ConsoleMenu();

        int result = menu.ShowMainMenu();

        Assert.AreEqual(1, result);
    }

    [TestMethod]
    public void ConfigureNewGame_ValidInput_ReturnsSettings()
    {
        Console.SetIn(new StringReader("2\n3\nn\nАня\nОлег\n"));

        var menu = new ConsoleMenu();

        NewGameSettings result = menu.ConfigureNewGame();

        Assert.AreEqual(2, result.PlayerCount);
        Assert.AreEqual("Large", result.BoardId);
        Assert.AreEqual(1, result.DiceMinValue);
        Assert.AreEqual(6, result.DiceMaxValue);

        Assert.AreEqual(2, result.PlayerNames.Count);
        Assert.AreEqual("Аня", result.PlayerNames[0]);
        Assert.AreEqual("Олег", result.PlayerNames[1]);
    }

    [TestMethod]
    public void ConfigureNewGame_CustomDiceRange_ReturnsCustomValues()
    {
        Console.SetIn(new StringReader("1\n1\ny\n2\n8\nAlice\n"));

        var menu = new ConsoleMenu();

        NewGameSettings result = menu.ConfigureNewGame();

        Assert.AreEqual(2, result.DiceMinValue);
        Assert.AreEqual(8, result.DiceMaxValue);
    }

    [TestMethod]
    public void ConfigureNewGame_InvalidDiceValuesThenValid_ReturnsCorrectValues()
    {
        Console.SetIn(new StringReader("1\n1\ny\n0\n3\n2\n7\nAlice\n"));

        var menu = new ConsoleMenu();

        NewGameSettings result = menu.ConfigureNewGame();

        Assert.AreEqual(3, result.DiceMinValue);
        Assert.AreEqual(7, result.DiceMaxValue);
    }
}