
namespace BoardGame.Core;

//большая по размеру карта (101 клеточка)
public sealed class LargeBoard : IBoardVariant
{
    public string Name => "Большая";

    public IReadOnlyList<Cell> CreateCells()
    {
        var cells = new Cell[101];

        for (int i = 0; i < cells.Length; i++)
            cells[i] = new Cell(CellType.Normal);


        cells[5] = new Cell(CellType.MoveForward, 3); //8
        cells[20] = new Cell(CellType.MoveForward, 5); //25
        cells[37] = new Cell(CellType.MoveForward, 4); //41
        cells[54] = new Cell(CellType.MoveForward, 6); //60
        cells[71] = new Cell(CellType.MoveForward, 5); //76
        cells[88] = new Cell(CellType.MoveForward, 7); //95

        cells[15] = new Cell(CellType.MoveBack, 4); //11
        cells[31] = new Cell(CellType.MoveBack, 6); //25
        cells[48] = new Cell(CellType.MoveBack, 5); //43
        cells[66] = new Cell(CellType.MoveBack, 7); //59
        cells[82] = new Cell(CellType.MoveBack, 6); //76
        cells[97] = new Cell(CellType.MoveBack, 3); //94

        cells[10] = new Cell(CellType.SkipTurn);
        cells[26] = new Cell(CellType.SkipTurn);
        cells[42] = new Cell(CellType.SkipTurn);
        cells[55] = new Cell(CellType.SkipTurn);
        cells[77] = new Cell(CellType.SkipTurn);
        cells[93] = new Cell(CellType.SkipTurn);

        cells[100] = new Cell(CellType.Finish);

        return cells;
    }
}
