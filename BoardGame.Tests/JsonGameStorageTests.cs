using BoardGame.Core;
using System.Text.Json;

namespace BoardGame.Tests;

[TestClass]
public class JsonGameStorageTests
{
    private JsonGameStorage _storage = null!;
    private string _path = null!;

    //срабатывает перед каждым тестом
    [TestInitialize]
    public void Setup()
    {
        _storage = new JsonGameStorage();
        _path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.json");
    }

    //срабатывается после каждого теста
    [TestCleanup]
    public void Cleanup()
    {
        if (File.Exists(_path)) File.Delete(_path);
    }

    //сохранение
    [TestMethod]
    public void Save_NullState_Throws()
    {
        Assert.ThrowsException<ArgumentNullException>(() => _storage.Save(null!, _path));
    }

    [TestMethod]
    public void Save_EmptyPath_Throws()
    {
        var state = CreateGameState();

        Assert.ThrowsException<ArgumentException>(() => _storage.Save(state, ""));
    }

    [TestMethod]
    public void Save_CreatesJsonFile()
    {
        var state = CreateGameState();

        _storage.Save(state, _path);

        Assert.IsTrue(File.Exists(_path));
        Assert.IsTrue(new FileInfo(_path).Length > 0);
    }

    //загрузка
    [TestMethod]
    public void Load_EmptyPath_Throws()
    {
        Assert.ThrowsException<ArgumentException>(() => _storage.Load(""));
    }

    [TestMethod]
    public void Load_FileDoesNotExist_Throws()
    {
        Assert.ThrowsException<FileNotFoundException>(() => _storage.Load(_path));
    }

    [TestMethod]
    public void SaveAndLoad_RestoresGameState()
    {
        var state = CreateGameState();

        _storage.Save(state, _path);
        var loadedState = _storage.Load(_path);

        Assert.AreEqual(state.BoardId, loadedState.BoardId);
        Assert.AreEqual(state.CurrentPlayerIndex, loadedState.CurrentPlayerIndex);
        Assert.AreEqual(state.Players.Count, loadedState.Players.Count);

        for (int i = 0; i < state.Players.Count; i++)
        {
            Assert.AreEqual(state.Players[i].Name, loadedState.Players[i].Name);
            Assert.AreEqual(state.Players[i].Position, loadedState.Players[i].Position);
            Assert.AreEqual(state.Players[i].SkipNextTurn, loadedState.Players[i].SkipNextTurn);
        }

        Assert.AreEqual(state.IsFinished, loadedState.IsFinished);
        CollectionAssert.AreEqual(state.WinnerIndices.ToList(), loadedState.WinnerIndices.ToList());
    }

    
    [TestMethod]
    public void SaveAndLoad_FinishedGame_RestoresWinner()
    {
        var state = CreateGameState();

        state.SetWinner(1);
        state.Finish();

        _storage.Save(state, _path);
        var loadedState = _storage.Load(_path);

        Assert.AreEqual(1, loadedState.WinnerIndices.Count);
        Assert.AreEqual(1, loadedState.WinnerIndices[0]);
        Assert.IsTrue(loadedState.IsFinished);
    }

    //validate

    [TestMethod]
    public void Load_InvalidJson_Throws()
    {
        File.WriteAllText(_path, "{ invalid json }");

        Assert.ThrowsException<JsonException>(() => _storage.Load(_path));
    }

    [TestMethod]
    public void Load_FinishedGameWithoutWinners_Throws()
    {
        //записываем многострочную строку
        File.WriteAllText(_path,
        """
        {
            "BoardId": "Small",
            "DiceMinValue": 0,
            "DiceMaxValue": 6,
            "Players": [],
            "CurrentPlayerIndex": 0,
            "WinnerIndices": [],
            "IsFinished": true
        }
        """);

        Assert.ThrowsException<InvalidOperationException>(() => _storage.Load(_path));
    }

    //вспомогательный метод для тестирования
    private static GameState CreateGameState()
    {
        var player1 = new Player("Аня", 3);
        var player2 = new Player("Олег", 5);

        player2.SkipTurn();

        var players = new List<Player>
        {
            player1,
            player2
        };

        return new GameState("Small", players, 1,6,0);
    }
}
