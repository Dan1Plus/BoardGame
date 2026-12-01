namespace BoardGame.Core;

//интерфейс, который определяет сами карты, а также позволяет разработчикам
//внедрять свои карты в будующем, наследуясь от него
public interface IBoardVariant
{
    //имя карты
    string Name { get; }
    //сборка клеток для карты
    IReadOnlyList<Cell> CreateCells();
}