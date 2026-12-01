using BoardGame.Core;

namespace BoardGame.Tests;

[TestClass]
public class BoardTests
{
    [TestMethod]
    public void Constructor_NullCells_Throws()
    {
        Assert.ThrowsException<ArgumentNullException>(() => new Board(null, 6));
    }

    [TestMethod]
    public void Constructor_EmptyCells_Throws()
    {
        Assert.ThrowsException<ArgumentException>(() => new Board(Array.Empty<Cell>(), 6));
    }

    [TestMethod]
    public void Constructor_NegativeRange_Throws()
    {
        var cells = new[] { new Cell(CellType.Normal) };
        Assert.ThrowsException<ArgumentException>(() => new Board(cells, -1));
    }

    [TestMethod]
    public void LastIndex_IsCountMinusOne()
    {
        var board = new Board(new SmallBoard().CreateCells(), 6);
        Assert.AreEqual(19, board.LastIndex);
    }

    [TestMethod]
    public void GetCell_ValidIndex_ReturnsCell()
    {
        var board = new Board(new SmallBoard().CreateCells(), 6);
        Assert.AreEqual(CellType.SkipTurn, board.GetCell(8).Type);
    }

    [TestMethod]
    public void GetCell_NegativeIndex_Throws()
    {
        var board = new Board(new SmallBoard().CreateCells(), 6);
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => board.GetCell(-1));
    }

    // ---------- GetUpcomingSpecialCells ----------

    [TestMethod]
    public void UpcomingSpecial_NegativeFromIndex_Throws()
    {
        var board = new Board(new SmallBoard().CreateCells(), 6);
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => board.GetUpcomingSpecialCells(-1));
    }

    [TestMethod]
    public void UpcomingSpecial_OutOfRangeIndex_Throws()
    {
        var board = new Board(new SmallBoard().CreateCells(), 6);
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => board.GetUpcomingSpecialCells(20));
    }


    [TestMethod]
    public void UpcomingSpecial_ReturnsSpecialCellsInRange()
    {
        var board = new Board(new SmallBoard().CreateCells(), 6);
        var result = board.GetUpcomingSpecialCells(0);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(2, result[0].Index);
        Assert.AreEqual(CellType.MoveForward, result[0].Cell.Type);
    }
}