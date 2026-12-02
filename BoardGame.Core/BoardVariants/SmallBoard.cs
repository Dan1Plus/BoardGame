namespace BoardGame.Core;

//маленькая по размеру карта (21 клеточка)

public sealed class SmallBoard : IBoardVariant
{
    public string Name => "Маленькая";

    public IReadOnlyList<Cell> CreateCells() => new Cell[]
    {
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.MoveForward, 2),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.MoveBack, 2),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.SkipTurn),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.MoveForward, 3),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.MoveBack, 3),
        new(CellType.Normal),
        new(CellType.SkipTurn),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.Finish)
    };
}