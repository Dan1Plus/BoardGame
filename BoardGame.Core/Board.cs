namespace BoardGame.Core;

//класс, в котором находятся методы и поля, раскрывающие функционал карты

public sealed class Board
{
    //поле для карты состоит из списка клеток, доступного только для чтения
    private readonly IReadOnlyList<Cell> _cells;
    //значение максимального просмотра вперёд для метода GetUpcomingSpecialCells
    private readonly int _lookAheadRange;
    public IReadOnlyList<Cell> Cells => _cells;

    public Board(IReadOnlyList<Cell> cells, int lookAheadRange)
    {
        if (cells is null) throw new ArgumentNullException(nameof(cells));
        if (cells.Count == 0) throw new ArgumentException("ОШИБКА! Карта не может быть пустой", nameof(cells));
        if (lookAheadRange < 0) throw new ArgumentException("ОШИБКА! Радиус просмотра не может быть отрицательным", nameof(lookAheadRange));

        _cells = cells;
        _lookAheadRange = lookAheadRange;
    }

    //свойство, возвращающее индекс последней клетки
    public int LastIndex => _cells.Count - 1;

    //метод, возвращающий клетку карты по индексу
    public Cell GetCell(int index)
    {
        if (index < 0 || index > LastIndex) throw new ArgumentOutOfRangeException(nameof(index), $"ОШИБКА! Индекс {index} вне поля [0..{LastIndex}]");
        return _cells[index];
    }

    //метод, находящий в шести ближайших клетках "особенные"; возвращает их индексы и самы клетки
    public IReadOnlyList<(int Index, Cell Cell)> GetUpcomingSpecialCells(int fromIndex)
    {
        if (fromIndex < 0 || fromIndex > LastIndex) throw new ArgumentOutOfRangeException(nameof(fromIndex), $"ОШИБКА! Индекс {fromIndex} вне поля [0..{LastIndex}]");

        var result = new List<(int Index, Cell Cell)>();
        int end = Math.Min(fromIndex + _lookAheadRange, LastIndex);

        for (int i = fromIndex + 1; i <= end; i++)
        {
            if (_cells[i].Type != CellType.Normal)
                result.Add((i, _cells[i]));
        }

        return result;
    }
}