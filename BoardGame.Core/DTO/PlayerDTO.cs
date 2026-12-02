namespace BoardGame.Core;

//DTO для сериализации игрока
public sealed class PlayerDto
{
    public required string Name { get; init; }
    public required int Position { get; init; }
    public required bool SkipNextTurn { get; init; }
}