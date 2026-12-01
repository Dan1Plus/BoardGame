using BoardGame.Core;

namespace BoardGame.Tests;

[TestClass]
public class GameTests
{
    [TestMethod]
    public void Constructor_NullBoard_Throws() => Assert.ThrowsException<ArgumentNullException>(() => new Game(null, new Dice(), new GameState("Small", new List<Player> { new Player("Аня") })));

    [TestMethod]
    public void Constructor_NullDice_Throws() => Assert.ThrowsException<ArgumentNullException>(() => new Game(new Board(new SmallBoard().CreateCells(), 6), null, new GameState("Small", new List<Player> { new Player("Аня") })));

    [TestMethod]
    public void Constructor_NullState_Throws() => Assert.ThrowsException<ArgumentNullException>(() => new Game(new Board(new SmallBoard().CreateCells(), 6), new Dice(), null));

    [TestMethod]
    public void MakeMove_PlainBoard_PositionInValidRange()
    {
        Game game = new Game(new Board(new SmallBoard().CreateCells(), 6), new Dice(), new GameState("Small", new List<Player> { new Player("Аня") }));

        var result = game.MakeMove();

        //кубик 1..6
        Assert.IsTrue(result.DiceValue >= 1 && result.DiceValue <= 6);
        //позиция после кубика = from + diceValue (обрезано по LastIndex)
        Assert.AreEqual(result.FromPosition + result.DiceValue, result.ToPositionAfterDice);
        Assert.IsFalse(result.WasSkipTurnConsumed);
        Assert.IsFalse(result.PlayerReachedFinish);
        Assert.IsFalse(result.GameFinished);
    }

    [TestMethod]
    public void MakeMove_SkipNextTurn_ConsumesSkipAndStaysInPlace()
    {
        var state = new GameState("Small", new List<Player> { new Player("Аня") });
        state.Players[0].MoveTo(4);
        state.Players[0].SkipTurn();

        var game = new Game(new Board(new SmallBoard().CreateCells(), 6), new Dice(), state);
        var result = game.MakeMove();

        Assert.IsTrue(result.WasSkipTurnConsumed);
        Assert.AreEqual(4, result.FromPosition);
        Assert.AreEqual(4, result.FinalPosition);
        Assert.AreEqual(0, result.DiceValue);
        Assert.IsFalse(state.Players[0].SkipNextTurn);
    }

    [TestMethod]
    public void MakeMove_FromPosition14_AnyDiceReachesFinish()
    {
        var state = new GameState("Small", new List<Player> { new Player("Аня") });
        state.Players[0].MoveTo(19);
        var game = new Game(new Board(new SmallBoard().CreateCells(), 6), new Dice(), state);

        var result = game.MakeMove();

        Assert.AreEqual(20, result.ToPositionAfterDice);
        Assert.AreEqual(20, result.FinalPosition);
        Assert.IsTrue(result.PlayerReachedFinish);
        Assert.IsTrue(state.WinnerIndices.Contains(0));
        Assert.IsTrue(result.GameFinished);
    }

    [TestMethod]
    public void MakeMove_PlayerFinishes_NotEndOfRound_GameNotFinished()
    {
        var state = new GameState("Small", new List<Player> { new Player("Аня"), new Player("Олег") });
        state.Players[0].MoveTo(19);
        var game = new Game(new Board(new SmallBoard().CreateCells(), 6), new Dice(), state);

        game.MakeMove();

        Assert.IsTrue(state.WinnerIndices.Contains(0));
        Assert.IsFalse(state.IsFinished);
    }
}