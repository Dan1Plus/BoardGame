using BoardGame.Core;

//DTO для сериализации состояния игры

public sealed class GameStateDto
{
    public required string BoardId { get; init; }
    public required int DiceMinValue { get; init; }
    public required int DiceMaxValue { get; init; }
    public required IReadOnlyList<PlayerDto> Players { get; init; }
    public required int CurrentPlayerIndex { get; init; }
    public required IReadOnlyList<int> WinnerIndices { get; init; }
    public required bool IsFinished { get; init; }
}