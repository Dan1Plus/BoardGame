namespace BoardGame.Core;

//класс механики игры - перемещение по клеткам и эффекты от них
public sealed class Game
{
    //игровое поле
    private readonly Board _board;
    public Board Board => _board;
    //игральный кубик
    private readonly Dice _dice;
    //состояние игры
    private readonly GameState _state;
    public GameState State => _state;

    public Game(Board board, Dice dice, GameState state)
    {
        _board = board ?? throw new ArgumentNullException(nameof(board));
        _dice = dice ?? throw new ArgumentNullException(nameof(dice));
        _state = state ?? throw new ArgumentNullException(nameof(state));
    }

    //метод для хода
    public MoveResult MakeMove()
    {
        if (_state.IsFinished) throw new InvalidOperationException("ОШИБКА! Игра завершена, ходы не принимаются");

        //определение текущего игрока и его индекса
        int playerIndex = _state.CurrentPlayerIndex;
        var player = _state.Players[playerIndex];
        //определяем, конец ли это для turn
        bool isEndOfRound = playerIndex == _state.Players.Count - 1;

        //обработка сценария пропуска хода
        if (player.SkipNextTurn)
        {
            //убираем флаг пропуска хода
            player.ClearSkip();

            //если это был последний в turn и есть победители — закончить
            //иначе - передаём ход следующему игроку
            if (isEndOfRound && _state.WinnerIndices.Count > 0) _state.Finish();
            else _state.NextPlayer();

            return new MoveResult
            {
                PlayerIndex = playerIndex,
                DiceValue = 0,
                FromPosition = player.Position,
                ToPositionAfterDice = player.Position,
                CellTypeHit = CellType.Normal,
                CellValue = 0,
                FinalPosition = player.Position,
                WasSkipTurnConsumed = true,
                SkippedTurn = false,
                PlayerReachedFinish = false,
                GameFinished = _state.IsFinished 
            };
        }

        //сценарий обычного хода
        //бросаем кубик
        int diceValue = _dice.Roll();
        //фиксируем начальную позицию
        int fromPosition = player.Position;
        //считаем новую позицию после броска кубика
        int toPositionAfterDice = Math.Min(fromPosition + diceValue, _board.LastIndex);
        //перемещаем игрока по кубику
        player.MoveTo(toPositionAfterDice);
        //определяем клетку
        var cell = _board.GetCell(toPositionAfterDice);
        bool skippedTurn = false;
        //определяем поведение в зависимости от типа клетки
        switch (cell.Type)
        {
            case CellType.Normal:
                break;
            case CellType.SkipTurn:
                player.SkipTurn();
                skippedTurn = true;
                break;
            case CellType.MoveBack:
                player.MoveTo(Math.Max(0, toPositionAfterDice - cell.Value));
                break;
            case CellType.MoveForward:
                player.MoveTo(Math.Min(_board.LastIndex, toPositionAfterDice + cell.Value));
                break;
        }
        //зафиксировали позицию игрока на конец хода
        int finalPosition = player.Position;

        //дошёл ли игрок сейчас до финиша?
        bool playerReachedFinish = finalPosition == _board.LastIndex;
        //да - добавили его индекс к победитлям
        if (playerReachedFinish) _state.SetWinner(playerIndex);
        //если это конец turn и есть победители - то конец игры
        if (isEndOfRound && _state.WinnerIndices.Count > 0) _state.Finish();
        else _state.NextPlayer();

        return new MoveResult 
        {
            PlayerIndex = playerIndex,
            DiceValue = diceValue,
            FromPosition = fromPosition,
            ToPositionAfterDice = toPositionAfterDice,
            CellTypeHit = cell.Type,
            CellValue = cell.Value,
            FinalPosition = finalPosition,
            WasSkipTurnConsumed = false,
            SkippedTurn = skippedTurn,
            PlayerReachedFinish = playerReachedFinish,
            GameFinished = _state.IsFinished 
        };
    }
}