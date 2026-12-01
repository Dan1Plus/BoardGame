using BoardGame.Core;

namespace BoardGame.Tests;

[TestClass]
public class CellTests
{
    [TestMethod]
    public void Normal_HasZeroValue()
    {
        var cell = new Cell(CellType.Normal);
        Assert.AreEqual(0, cell.Value);
    }

    [TestMethod]
    public void NormalWithValue_Throws()
    {
        Assert.ThrowsException<ArgumentException>(() => new Cell(CellType.Normal, 5));
    }

    [TestMethod]
    public void SkipTurn_HasZeroValue()
    {
        var cell = new Cell(CellType.SkipTurn);
        Assert.AreEqual(0, cell.Value);
    }

    [TestMethod]
    public void SkipTurnlWithValue_Throws()
    {
        Assert.ThrowsException<ArgumentException>(() => new Cell(CellType.SkipTurn, 5));
    }

    [TestMethod]
    public void MoveForward_StoresValue()
    {
        var cell = new Cell(CellType.MoveForward, 3);
        Assert.AreEqual(3, cell.Value);
    }

    [TestMethod]
    public void MoveForwardWithZeroValue_Throws()
    {
        Assert.ThrowsException<ArgumentException>(() => new Cell(CellType.MoveForward, 0));
    }

    [TestMethod]
    public void MoveBackWithNegativeValue_Throws()
    {
        Assert.ThrowsException<ArgumentException>(() => new Cell(CellType.MoveBack, -2));
    }
}