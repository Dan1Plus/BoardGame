namespace BoardGame.Core;

//средняя по размерам карта (51 клеточка)
public sealed class MediumBoard : IBoardVariant
{
    public string Name => "Средняя";

    public IReadOnlyList<Cell> CreateCells() => new Cell[]
    {
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.MoveForward, 2),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.SkipTurn),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.MoveBack, 3),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.MoveForward, 4),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.SkipTurn),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.MoveBack, 5),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.MoveForward, 3),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.SkipTurn),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.MoveBack, 2),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.MoveForward, 5),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.Normal),
        new(CellType.SkipTurn),
        new(CellType.MoveBack, 2),
        new(CellType.Normal),
        new(CellType.Finish)
    };
}