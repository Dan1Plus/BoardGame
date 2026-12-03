using BoardGame.Core;

namespace BoardGame;

//класс вывода работы игры в консоль
public class ConsoleRender
{
    //показ интро при запуске приложения
    public void ShowApplicationBanner()
    {
        Console.WriteLine("=============ГОНОЧКИ==============");
        Thread.Sleep(400);
        Console.Write("    разработчик:");
        Thread.Sleep(400);
        Console.WriteLine(" Данила Плясунов  ");
        Thread.Sleep(600);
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
        Console.Write("\nУ");
        Thread.Sleep(500);
        Console.Write("Д");
        Thread.Sleep(500);
        Console.Write("А");
        Thread.Sleep(500);
        Console.Write("Ч");
        Thread.Sleep(500);
        Console.Write("И");
        Thread.Sleep(500);
        Console.Write("!");
        Thread.Sleep(500);
    }

    //текущее состояние игры
    public void ShowGameState(GameState state, IBoardVariant boardVariant)
    {
        Console.Clear();
        Console.WriteLine("========== ТЕКУЩЕЕ СОСТОЯНИЕ ==========");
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

        Console.Write($"\n{player.Name} бросает кубик: ");
        Thread.Sleep(500);
        Console.Write(".");
        Thread.Sleep(500);
        Console.Write(".");
        Thread.Sleep(500);
        Console.WriteLine(".");
        Thread.Sleep(500);
        Console.Write($"Выпало: ");
        Thread.Sleep(500);
        Console.WriteLine(result.DiceValue);
        Thread.Sleep(500);
        Console.WriteLine($"Позиция до броска: {result.FromPosition}");
        Console.WriteLine($"Позиция после броска: {result.ToPositionAfterDice}");

        if (result.CellTypeHit != CellType.Normal)
        {
            Console.WriteLine($"Попадание на особую клетку: {GetCellDescription(result.CellTypeHit, result.CellValue)}");
            if (result.CellTypeHit != CellType.SkipTurn && result.CellTypeHit != CellType.Finish)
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
            Console.WriteLine($"{player.Name} уже на финише!");
        }
    }

    //завершение игры
    public void ShowGameFinished(GameState state)
    {
        Console.Clear();
        Console.WriteLine("========== ИГРА ЗАВЕРШЕНА ==========");
        Console.WriteLine("До финиша доехали:");

        for (int i = 0; i < state.WinnerIndices.Count; i++)
        {
            Thread.Sleep(500);
            Console.WriteLine($"{state.Players[state.WinnerIndices[i]].Name}");
        }
        Thread.Sleep(500);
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

        foreach (var (index, cell) in specialCells) Console.WriteLine($"Клетка {index}: {GetCellDescription(cell.Type, cell.Value)}");
    }

    //сообщение об успешном сохранении
    public void ShowGameSaved(string path)
    {
        Console.WriteLine($"\nИгра сохранена: {path}");
    }

    //сообщение об ошибке
    public void ShowError(string message)
    {
        Console.WriteLine($"\n{message}");
    }

    //текстовое отображение особых клеток
    private string GetCellDescription(CellType type, int value)
    {
        return type switch
        {
            CellType.MoveBack => $"Поворот не туда (откат на {value})",
            CellType.MoveForward => $"Быстрый путь (продвижение вперёд на {value})",
            CellType.SkipTurn => "Яма (пропуск хода)",
            CellType.Finish => "Финиш"
        };
    }
}

