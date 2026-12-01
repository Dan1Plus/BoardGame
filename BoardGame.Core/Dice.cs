namespace BoardGame.Core;

//класс игрального кубика
public sealed class Dice
{
    //минимальное значение игрального кубика
    public int MinValue { get; }
    //максимальное значение игрального кубика
    public int MaxValue {  get; }

    public Dice(int minValue = 1, int maxValue = 6)
    {
        if (minValue < 1) throw new ArgumentOutOfRangeException(nameof(minValue),"Минимум кубика должен быть >= 1");

        if (maxValue < minValue) throw new ArgumentOutOfRangeException(nameof(maxValue), "Максимум кубика должен быть >= минимума");

        MinValue = minValue;
        MaxValue = maxValue;
    }

    //метод броска игрального кубика (генерация рандомного значения)
    public int Roll() => Random.Shared.Next(MinValue, MaxValue + 1);
}