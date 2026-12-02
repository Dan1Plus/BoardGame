namespace BoardGame.Core;

//класс состояния игры (также необходим для последующего сохранения)
public sealed class GameState
{
    //id текущей карты
    public string BoardId { get; }
    //диапазон игрального кубика
    public int DiceMinValue { get; }
    public int DiceMaxValue { get; }
    //игроки (их состояние)
    public IReadOnlyList<Player> Players { get; }
    //текущий игрок (чей ход)
    public int CurrentPlayerIndex { get; private set; }
    //индекс победителя
    private List<int> _winners;
    public IReadOnlyList<int> WinnerIndices => _winners;
    //закончена ли игра
    public bool IsFinished { get; private set; }

    public GameState(string boardId, IReadOnlyList<Player> players, int diceMinValue, int diceMaxValue, int currentPlayerIndex = 0)
    {
        if (string.IsNullOrWhiteSpace(boardId)) throw new ArgumentException("ОШИБКА! Id карты не может быть пустым", nameof(boardId));

        if (players is null) throw new ArgumentNullException(nameof(players));

        if (players.Count < 1 || players.Count > 4) throw new ArgumentException("ОШИБКА! Должен быть хотя бы один игрок", nameof(players));

        if (currentPlayerIndex < 0 || currentPlayerIndex >= players.Count) throw new ArgumentOutOfRangeException(nameof(currentPlayerIndex), $"Индекс текущего игрока {currentPlayerIndex} вне диапазона [0..{players.Count - 1}]");

        if (diceMinValue < 1) throw new ArgumentOutOfRangeException(nameof(diceMinValue), "Минимум кубика должен быть >= 1");

        if (diceMaxValue < diceMinValue) throw new ArgumentOutOfRangeException(nameof(diceMaxValue), "Максимум кубика должен быть >= минимума");

        BoardId = boardId;
        Players = players;
        DiceMinValue = diceMinValue;
        DiceMaxValue = diceMaxValue;
        CurrentPlayerIndex = currentPlayerIndex;
        _winners = new List<int>();
        IsFinished = false;
    }

    //метод перехода к следующему игроку
    public void NextPlayer()
    {
        CurrentPlayerIndex = (CurrentPlayerIndex + 1) % Players.Count;
    }
    //метод фиксации победителя
    public void SetWinner(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex >= Players.Count) throw new ArgumentOutOfRangeException(nameof(playerIndex), $"ОШИБКА! Индекс победителя {playerIndex} вне диапазона [0..{Players.Count - 1}]");

        _winners.Add(playerIndex);
    }

    //метод фиксации конца игры
    public void Finish()
    {
        if (_winners.Count == 0) throw new InvalidOperationException("ОШИБКА! Нельзя завершить игру без победителей");
        IsFinished = true;
    }
}