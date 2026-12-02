using BoardGame.Core;

//DTO для сериализации состояния игры
public sealed class GameStateDto
{
    public string BoardId { get; set; }
    public List<PlayerDto> Players { get; set; }
    public int CurrentPlayerIndex { get; set; }
    public List<int> WinnerIndices { get; set; }
    public bool IsFinished { get; set; }
}