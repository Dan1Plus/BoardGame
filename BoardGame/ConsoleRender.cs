using BoardGame.Core;

namespace BoardGame;

//класс вывода работы игры в консоль
internal class  ConsoleRender
{
    //показ интро при запуске приложения
    public void ShowApplicationBanner()
    {
        Console.WriteLine("==================================");
        Console.WriteLine("             ГОНОЧКИ              ");
        Console.WriteLine("    разработчик: Данила Плясунов  ");
        Console.WriteLine("==================================");
    }

    //начало новой игры
    public void ShowGameStarted(GameState state, IBoardVariant boardVariant)
    {
        Console.Clear();

        Console.WriteLine("========== ИГРА НАЧИНАЕТСЯ! ==========");
        Console.WriteLine($"Карта: {boardVariant.Name}");
        Console.WriteLine($"Количество игроков: {state.Players.Count}");
        Console.WriteLine($"Диапазон кубика: {state.DiceMinValue}–{state.DiceMaxValue}");

        Console.WriteLine("\nУчастники:");

        for (int i = 0; i < state.Players.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {state.Players[i].Name}");
        }

        Console.WriteLine("\nУдачи!");
    }

    //текущее состояние игры
    public void ShowGameState(GameState state, IBoardVariant boardVariant)
    {
        Console.WriteLine("\n========== ТЕКУЩЕЕ СОСТОЯНИЕ ==========");
        Console.WriteLine($"Карта: {boardVariant.Name}");

        for (int i = 0; i < state.Players.Count; i++)
        {
            Player player = state.Players[i];

            string currentMarker = i == state.CurrentPlayerIndex ? " <-- Ходит сейчас" : "";

            string skipMarker = player.SkipNextTurn ? " (пропустит следующий ход)" : "";

            Console.WriteLine($"{i + 1}. {player.Name} | Позиция: {player.Position}{skipMarker}{currentMarker}");
        }
    }

    //результат хода
    public void ShowMoveResult(MoveResult result, GameState state)
    {
        Player player = state.Players[result.PlayerIndex];

        Console.WriteLine("\n========== РЕЗУЛЬТАТ ХОДА ==========");

        if (result.WasSkipTurnConsumed)
        {
            Console.WriteLine($"{player.Name} пропускает ход!");
            return;
        }

        Console.WriteLine($"{player.Name} бросает кубик: {result.DiceValue}");
        Console.WriteLine($"Позиция до броска: {result.FromPosition}");
        Console.WriteLine($"Позиция после броска: {result.ToPositionAfterDice}");

        if (result.CellTypeHit != CellType.Normal)
        {
            Console.WriteLine($"Попадание на особую клетку: {result.CellTypeHit} ({result.CellValue})");
            if (result.CellTypeHit != CellType.SkipTurn)
            {
                Console.WriteLine($"Произошло перемещение на позицию: {result.FinalPosition}");
            }
        }

        if (result.SkippedTurn)
        {
            Console.WriteLine($"{player.Name} пропустит следующий ход!");
        }

        if (result.PlayerReachedFinish)
        {
            Console.WriteLine($"{player.Name} достиг финиша!");
        }
    }

    //завершение игры
    public void ShowGameFinished(GameState state)
    {
        Console.WriteLine("\n========== ИГРА ЗАВЕРШЕНА ==========");
        Console.WriteLine("До финиша доехали:");

        for (int i = 0; i < state.WinnerIndices.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {state.Players[state.WinnerIndices[i]].Name}");
        }

        Console.WriteLine("\nПоздравляем победителей!");
    }

    //подсказокки об особых клетках поблизости
    public void ShowNearbySpecialCells(IReadOnlyList<(int Index, Cell Cell)> specialCells)
    {
        Console.WriteLine("\n========== ОСОБЫЕ КЛЕТКИ ПОБЛИЗОСТИ ==========");

        if (specialCells.Count == 0)
        {
            Console.WriteLine("Специальные клетки не замечены");
            return;
        }    

        foreach (var (index, cell) in specialCells) Console.WriteLine($"Клетка {index}: {cell.Type}, значение: {cell.Value}");
    }

    //сообщение об успешном сохранении
    public void ShowGameSaved(string path)
    {
        Console.WriteLine($"\nИгра сохранена: {path}");
    }

    //сообщение об ошибке
    public void ShowError(string message)
    {
        Console.WriteLine($"\nОшибка: {message}");
    }
}

