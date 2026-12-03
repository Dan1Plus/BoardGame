using BoardGame.Core;
namespace BoardGame;

//класс приложения, который всё собирает и запускает
public class GameApp
{
    private readonly ConsoleMenu _menu;
    private readonly ConsoleRender _render;
    private readonly IGameStorage _storage;
    //путь файла для сохранения и загрузки игры
    private readonly string _savePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "savegame.json");

    public GameApp(ConsoleMenu menu, ConsoleRender render, IGameStorage storage)
    {
        _menu = menu;
        _render = render;
        _storage = storage;
    }

    //запуск игры
    public void Run()
    {
        bool isRunning = true;

        while (isRunning)
        {
            int choice = _menu.ShowMainMenu();

            switch (choice)
            {
                case 1:
                    StartNewGame();
                    break;

                case 2:
                    LoadGame();
                    break;

                case 3:
                    isRunning = false;
                    break;
            }
        }
    }

    //запуск новой игры
    private void StartNewGame()
    {
        //получаем стартовые значения
        NewGameSettings settings = _menu.ConfigureNewGame();

        //воссоздаём состояние новой игры исходя из полученных значений
        IBoardVariant boardVariant = settings.BoardId switch
        {
            "Small" => new SmallBoard(),
            "Medium" => new MediumBoard(),
            "Large" => new LargeBoard(),
        };

        var board = new Board(boardVariant.CreateCells(), settings.DiceMaxValue);

        var players = settings.PlayerNames.Select(name => new Player(name)).ToList();

        var state = new GameState(settings.BoardId, players, settings.DiceMinValue, settings.DiceMaxValue);

        var dice = new Dice(state.DiceMinValue, state.DiceMaxValue);

        var game = new Game(board, dice, state);

        _render.ShowGameStarted(state, boardVariant);

        RunGame(game, boardVariant);
    }

    //загрузка игры из сохранения
    private void LoadGame()
    {
        try
        {
            //загружаем состояние игры
            GameState state = _storage.Load(_savePath);

            //определяем вариант карты по сохранённому ID
            IBoardVariant boardVariant = state.BoardId switch
            {
                "Small" => new SmallBoard(),
                "Medium" => new MediumBoard(),
                "Large" => new LargeBoard(),
                _ => throw new InvalidOperationException("Неизвестный тип карты в сохранении.")
            };

            //восстанавливаем игровое поле
            var board = new Board(boardVariant.CreateCells(), state.DiceMaxValue);

            //восстанавливаем кубик
            var dice = new Dice(state.DiceMinValue, state.DiceMaxValue);

            //создаём игру с загруженным состоянием
            var game = new Game(board, dice, state);

            //продолжаем игру
            RunGame(game, boardVariant);
        }
        catch (Exception ex)
        {
            _render.ShowError($"Не удалось загрузить игру: {ex.Message}");
        }
    }

    private void RunGame(Game game, IBoardVariant boardVariant)
    {
        bool returnToMainMenu = false;

        while (!game.State.IsFinished && !returnToMainMenu)
        {
            //вывод состояния игры
            _render.ShowGameState(game.State, boardVariant);

            //вывод особых клеток по близости
            var player = game.State.Players[game.State.CurrentPlayerIndex];
            if (!player.SkipNextTurn)
            {
                var specialCells = game.Board.GetUpcomingSpecialCells(player.Position);
                _render.ShowNearbySpecialCells(specialCells);
            }

            //реализация сценариев от игрока во время игры
            int choice;
            if (!player.SkipNextTurn) choice = _menu.ShowGameMenu();
            else choice = _menu.ShowGameMenuForSkipTurn();

            switch (choice)
            {
                //бросить кубик
                case 1:
                    {
                        MoveResult result = game.MakeMove();
                        if (!result.WasSkipTurnConsumed)
                        {
                            _render.ShowMoveResult(result, game.State);
                            Waiter();
                        }    
                        break;
                    }

                //сохранение игры 
                case 2:
                    try
                    {
                        _storage.Save(game.State, _savePath);
                        _render.ShowGameSaved(_savePath);
                        Waiter();
                    }
                    catch (Exception ex)
                    {
                        _render.ShowError($"ОШИБКА! Не удалось сохранить игру: {ex.Message}");
                        Waiter();
                    }
                    break;
                //выход в меню
                case 3:
                    returnToMainMenu = true;
                    break;
            }
        }

        if (game.State.IsFinished)
        {
            _render.ShowGameFinished(game.State);
            Waiter();
        }
    }

    private void Waiter()
    {
        Console.WriteLine("\nНажмите любую клавишу, чтобы продолжить...");
        Console.ReadKey();
    }
}
