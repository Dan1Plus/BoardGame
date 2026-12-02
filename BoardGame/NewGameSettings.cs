namespace BoardGame.Core;

//класс для удобной передачи данных из меню в игру, при поочерёдном вводе пользователем (постепенное DTO)
public class NewGameSettings
{
    public int PlayerCount { get; set; }
    public string BoardId { get; set; }
    // 1 и 6 - значения игрального кубика по умолчанию
    public int DiceMinValue { get; set; } = 1;
    public int DiceMaxValue { get; set; } = 6;
    public List<string> PlayerNames { get; set; } = new List<string>();
}