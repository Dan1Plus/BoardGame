using BoardGame.Core;

namespace BoardGame.Tests;

[TestClass]
public class GameStateTests
{
    [TestMethod]
    public void Constructor_EmptyBoardId_Throws()
    {
        Assert.ThrowsException<ArgumentException>(() => new GameState("", new List<Player> { new Player("Аня") },1,6));
    }

    [TestMethod]
    public void Constructor_EmptyPlayers_Throws()
    {
        Assert.ThrowsException<ArgumentException>(() => new GameState("Small", new List<Player>(), 1, 6));
    }

    [TestMethod]
    public void Constructor_NegativeCurrentPlayerIndex_Throws()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new GameState("Small", new List<Player> { new Player("Аня") }, 1,6,currentPlayerIndex: -1));
    }

    [TestMethod]
    public void Constructor_CurrentPlayerIndexEqualCount_Throws()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new GameState("Small", new List<Player> { new Player("Аня") }, 1,6, currentPlayerIndex: 1));
    }

    [TestMethod]
    public void Constructor_StoresBoardId()
    {
        var state = new GameState("Medium", new List<Player> { new Player("Аня") }, 1, 6);
        Assert.AreEqual("Medium", state.BoardId);
    }

    [TestMethod]
    public void Constructor_StoresPlayers()
    {
        var players = new List<Player> { new Player("Аня") };
        var state = new GameState("Small", players, 1, 6);
        Assert.AreEqual(1, state.Players.Count);
        Assert.AreSame(players[0], state.Players[0]);
    }

    [TestMethod]
    public void Constructor_DefaultCurrentPlayerIndex_IsZero()
    {
        var state = new GameState("Small", new List<Player> { new Player("Аня") }, 1, 6);
        Assert.AreEqual(0, state.CurrentPlayerIndex);
    }

    [TestMethod]
    public void Constructor_CustomCurrentPlayerIndex_IsStored()
    {
        var state = new GameState("Small", new List<Player> { new Player("Аня"), new Player("Олег") }, 1,6, currentPlayerIndex: 1);
        Assert.AreEqual(1, state.CurrentPlayerIndex);
    }

    [TestMethod]
    public void Constructor_FreshState_IsNotFinished()
    {
        var state = new GameState("Small", new List<Player> { new Player("Аня") }, 1, 6);
        Assert.IsFalse(state.IsFinished);
        Assert.AreEqual(0, state.WinnerIndices.Count);
    }

    [TestMethod]
    public void NextPlayer_FromFirst_MovesToSecond()
    {
        var state = new GameState("Small", new List<Player> { new Player("Аня"), new Player("Олег") }, 1, 6);
        state.NextPlayer();
        Assert.AreEqual(1, state.CurrentPlayerIndex);
    }

    [TestMethod]
    public void NextPlayer_FromLast_WrapsToFirst()
    {
        var state = new GameState("Small", new List<Player> { new Player("Аня"), new Player("Олег") }, 1,6, 1);
        state.NextPlayer();
        Assert.AreEqual(0, state.CurrentPlayerIndex);
    }

    [TestMethod]
    public void SetWinner_MultipleWinners_AllStored()
    {
        var state = new GameState("Small", new List<Player> { new Player("Аня") }, 1, 6);
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => state.SetWinner(2));
    }

    [TestMethod]
    public void SetWinner_Duplicate_IsIgnored()
    {
        var state = new GameState("Small", new List<Player> { new Player("Аня"), new Player("Олег") }, 1, 6);
        state.SetWinner(1);
        Assert.AreEqual(1, state.WinnerIndices[0]);
    }
}