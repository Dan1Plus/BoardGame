namespace BoardGame.Core;

//класс клетки игрового поля
public sealed class Cell
{
    public CellType Type { get; }
    public int Value { get; }

    public Cell(CellType type, int value = 0)
    {
        if (type is CellType.MoveBack or CellType.MoveForward && value <= 0)
            throw new ArgumentException("ОШИБКА! Для клеток отката/буста значение должно быть > 0", nameof(value));

        if (type is CellType.Normal or CellType.SkipTurn && value != 0)
            throw new ArgumentException("ОШИБКА! Для обычной клетки и пропуска хода значение должно быть 0", nameof(value));

        Type = type;
        Value = value;
    }
}
