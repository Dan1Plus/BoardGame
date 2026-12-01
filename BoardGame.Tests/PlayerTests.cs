using BoardGame.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BoardGame.Tests;

[TestClass]
public class PlayerTests
{

    [TestMethod]
    public void Constructor_NullName_Throws()
    {
        Assert.ThrowsException<ArgumentException>(() => new Player(""));
    }

    [TestMethod]
    public void Constructor_NegativeStartPosition_Throws()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Player("Игрок", startPosition: -1));
    }

    [TestMethod]
    public void Constructor_StoresName()
    {
        var player = new Player("Аня");
        Assert.AreEqual("Аня", player.Name);
    }

    [TestMethod]
    public void Constructor_DefaultStartPosition_IsZero()
    {
        var player = new Player("Аня");
        Assert.AreEqual(0, player.Position);
    }

    [TestMethod]
    public void Move_PositiveSteps_IncreasesPosition()
    {
        var player = new Player("Аня", startPosition: 3);
        player.MoveTo(7);
        Assert.AreEqual(7, player.Position);
    }

    [TestMethod]
    public void SkipTurn_SetsFlag()
    {
        var player = new Player("Аня");
        player.SkipTurn();
        Assert.IsTrue(player.SkipNextTurn);
    }

    [TestMethod]
    public void ClearSkip_ResetsFlag()
    {
        var player = new Player("Аня");
        player.SkipTurn();
        player.ClearSkip();
        Assert.IsFalse(player.SkipNextTurn);
    }
}