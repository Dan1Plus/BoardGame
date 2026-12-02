using System.Text.Json;

namespace BoardGame.Core;

//
public sealed class JsonGameStorage : IGameStorage
{
    //поля для читаемого вида у json-файла
    private static JsonSerializerOptions Options = new JsonSerializerOptions { WriteIndented = true };

    public void Save(GameState state, string path)
    {
        if (state is null) throw new ArgumentNullException(nameof(state));
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("ОШИБКА! Путь не может быть пустым", nameof(path));

        //создание GameStateDto на основе снимка (state)
        var dto = ToDto(state);
        //сериализация в спец. строку
        string json = JsonSerializer.Serialize(dto, Options);
        //запись строки
        File.WriteAllText(path, json);
    }

    public GameState Load(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("ОШИБКА! Путь не может быть пустым", nameof(path));
        if (!File.Exists(path)) throw new FileNotFoundException($"ОШИБКА! Файл сохранения не найден: {path}", path);

        //чтение файла в строку
        string json = File.ReadAllText(path);
        //десериализация строки в GameStateDto
        var dto = JsonSerializer.Deserialize<GameStateDto>(json, Options) ?? throw new InvalidOperationException("Пустой файл сохранения");

        return FromDto(dto);
    }

    //маппинг GameState в DTO
    private static GameStateDto ToDto(GameState state) 
    {
        return new GameStateDto
        {
            BoardId = state.BoardId,
            Players = state.Players.Select(p => new PlayerDto
            {
                Name = p.Name,
                Position = p.Position,
                SkipNextTurn = p.SkipNextTurn,
            }).ToList(),
            CurrentPlayerIndex = state.CurrentPlayerIndex,
            WinnerIndices = state.WinnerIndices.ToList(),
            IsFinished = state.IsFinished
        };
    }

    //маппинг DTO в GameState
    private static GameState FromDto(GameStateDto dto)
    {
        //восстанавливаем игроков: конструктор + SkipTurn при необходимости
        var players = new List<Player>(dto.Players.Count);
        foreach (var pd in dto.Players)
        {
            var player = new Player(pd.Name, pd.Position);
            if (pd.SkipNextTurn)
                player.SkipTurn();
            players.Add(player);
        }

        //GameState через конструктор
        var state = new GameState(dto.BoardId, players, dto.CurrentPlayerIndex);

        //победители — через SetWinner
        if (dto.WinnerIndices != null)
        {
            foreach (var winnerIndex in dto.WinnerIndices) state.SetWinner(winnerIndex);

            //флаг завершения — через Finish (только если есть победители)
            if (dto.IsFinished)
            {
                if (dto.WinnerIndices.Count == 0) throw new InvalidOperationException("ОШИБКА! Файл сохранения повреждён: IsFinished = true, но победителей нет");
                state.Finish();
            }
        }
        return state;
    }
}