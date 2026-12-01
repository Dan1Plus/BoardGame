namespace BoardGame.Core;

//класс игрока, отвечающий за передвижения и хранение имени
public sealed class Player
{
    //имя игрока
    public string Name { get; }
    //позиция игрока
    public int Position { get; private set; }
    //флаг о пропуске следующего хода
    public bool SkipNextTurn { get; private set; }

    public Player(string name, int startPosition = 0)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("ОШИБКА! Имя игрока не может быть пустым", nameof(name));
        if (startPosition < 0)
            throw new ArgumentOutOfRangeException(nameof(startPosition), "ОШИБКА! Стартовая позиция не может быть отрицательной");

        Name = name;
        Position = startPosition;
        SkipNextTurn = false;
    }

    //метод передвижения игрока
    public void MoveTo(int position)
    {
        if (position < 0) throw new ArgumentOutOfRangeException(nameof(position), "ОШИБКА! Позиция не может быть отрицательной");
        Position = position;
    }

    //смена флага о пропуске следующего хода
    public void SkipTurn()
    {
        SkipNextTurn = true;
    }

    public void ClearSkip()
    {
        SkipNextTurn = false;
    }
}