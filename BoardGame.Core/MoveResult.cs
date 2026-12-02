namespace BoardGame.Core;

//класс результата одного хода, описывающий "что произошло"
public sealed class MoveResult
{
    //кто ходил
    public required int PlayerIndex { get; init; }

    //значение на кубике
    public required int DiceValue { get; init; }

    //откуда игрок начал ход
    public required int FromPosition { get; init; }

    //куда пришёл по кубику
    public required int ToPositionAfterDice { get; init; }

    //тип клетки, на которую попал
    public required CellType CellTypeHit { get; init; }

    //значение эффекта клетки
    public required int CellValue { get; init; }

    //итоговая позиция после всех эффектов
    public required int FinalPosition { get; init; }

    //этот ход был пропущен
    public required bool WasSkipTurnConsumed { get; init; }

    //игрок теперь пропускает следующий ход
    public required bool SkippedTurn { get; init; }

    //игрок дошёл до финиша за этот ход?
    public required bool PlayerReachedFinish { get; init; }

    //игра закончилась после этого хода?
    public required bool GameFinished {get; init; }
}