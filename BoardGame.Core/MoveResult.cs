namespace BoardGame.Core;

//класс результата одного хода, описывающий "что произошло"
public sealed class MoveResult
{
    //кто ходил
    public int PlayerIndex { get; }

    //значение на кубике
    public int DiceValue { get; }

    //откуда игрок начал ход
    public int FromPosition { get; }

    //куда пришёл по кубику
    public int ToPositionAfterDice { get; }

    //тип клетки, на которую попал
    public CellType CellTypeHit { get; }

    //значение эффекта клетки
    public int CellValue { get; }

    //итоговая позиция после всех эффектов
    public int FinalPosition { get; }

    //этот ход был пропущен
    public bool WasSkipTurnConsumed { get; }

    //игрок теперь пропускает следующий ход
    public bool SkippedTurn { get; }

    //игрок дошёл до финиша за этот ход?
    public bool PlayerReachedFinish { get; }

    //игра закончилась после этого хода?
    public bool GameFinished {get;}

    public MoveResult(
        int playerIndex,
        int diceValue,
        int fromPosition,
        int toPositionAfterDice,
        CellType cellTypeHit,
        int cellValue,
        int finalPosition,
        bool wasSkipTurnConsumed,
        bool skippedTurn,
        bool playerReachedFinish,
        bool gameFinished)
    {
        PlayerIndex = playerIndex;
        DiceValue = diceValue;
        FromPosition = fromPosition;
        ToPositionAfterDice = toPositionAfterDice;
        CellTypeHit = cellTypeHit;
        CellValue = cellValue;
        FinalPosition = finalPosition;
        WasSkipTurnConsumed = wasSkipTurnConsumed;
        SkippedTurn = skippedTurn;
        PlayerReachedFinish = playerReachedFinish;
        GameFinished = gameFinished;
    }
}