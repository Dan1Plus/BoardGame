namespace BoardGame.Core;

//DTO для сериализации игрока
public sealed class PlayerDto
{
    public string Name { get; set; }
    public int Position { get; set; }
    public bool SkipNextTurn { get; set; }
}