namespace BoardGame.Core;

//класс игрального кубика
public sealed class Dice
{
    //минимальное значение игрального кубика
    public int MinValue { get; }
    //максимальное значение игрального кубика
    public int MaxValue {  get; }

    public Dice(int minValue, int maxValue)
    {
        MinValue = minValue;
        MaxValue = maxValue;
    }

    //метод броска игрального кубика (генерация рандомного значения)
    public int Roll() => Random.Shared.Next(MinValue, MaxValue + 1);
}