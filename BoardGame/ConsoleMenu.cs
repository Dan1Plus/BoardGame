using BoardGame.Core;
namespace BoardGame;

//класс, реализующий ввод данных и команд игроком
public class ConsoleMenu
{
    //главное меню
    public int ShowMainMenu()
    {
        Console.Clear();
        Console.WriteLine("========== ГЛАВНОЕ МЕНЮ ==========");
        Console.WriteLine("1. Новая игра");
        Console.WriteLine("2. Загрузить игру");
        Console.WriteLine("3. Выход");

        return ReadIntInRange("Ваш выбор: ", 1, 3);
    }

    //настройка новой игры
    public NewGameSettings ConfigureNewGame()
    {
        var settings = new NewGameSettings();

        Console.WriteLine("\n========== НОВАЯ ИГРА ==========");

        //количество игроков
        settings.PlayerCount = ReadIntInRange("Количество игроков (1-4): ", 1, 4);

        //выбор карты
        Console.WriteLine("\n========== ВЫБОР КАРТЫ ==========");
        Console.WriteLine("1. Маленькая");
        Console.WriteLine("2. Средняя");
        Console.WriteLine("3. Большая");

        int choice = ReadIntInRange("Ваш выбор: ", 1, 3);

        settings.BoardId = choice switch
        {
            1 => "Small",
            2 => "Medium",
            3 => "Large",
        };

        //настройка кубика
        Console.WriteLine("\n========== НАСТРОЙКА КУБИКА ==========");
        Console.WriteLine("По умолчанию кубик имеет значения от 1 до 6.");
        Console.Write("Изменить диапазон? (y/n): ");

        if (ReadYesNo())
        {
            settings.DiceMinValue = ReadIntInRange("Минимальное значение: ", 1, int.MaxValue);
            settings.DiceMaxValue = ReadIntInRange("Максимальное значение: ", settings.DiceMinValue, int.MaxValue);
        }

        //имена игроков
        Console.WriteLine("\n========== ИМЕНА ИГРОКОВ ==========");

        for (int i = 0; i < settings.PlayerCount; i++)
        {
            Console.Write($"Имя игрока {i + 1}: ");

            string input;
            do
            {
                input = (Console.ReadLine() ?? "").Trim();
                if (string.IsNullOrWhiteSpace(input)) Console.Write("Имя не может быть пустым. Повторите ввод: ");
            } while (input == "");
            settings.PlayerNames.Add(input);
        }

        return settings;
    }

    //меню во время игры
    public int ShowGameMenu()
    {
        Console.WriteLine("\n========== ИГРА ==========");
        Console.WriteLine("1. Бросить кубик");
        Console.WriteLine("2. Сохранить игру");
        Console.WriteLine("3. Вернуться в главное меню");

        return ReadIntInRange("Ваш выбор: ", 1, 3);
    }

    public int ShowGameMenuForSkipTurn()
    {
        Console.WriteLine("\n========== ИГРА ==========");
        Console.WriteLine("1. Пропустить ход");
        Console.WriteLine("2. Сохранить игру");
        Console.WriteLine("3. Вернуться в главное меню");

        return ReadIntInRange("Ваш выбор: ", 1, 3);
    }

    //ввод целого числа в заданном диапазоне (вспомогательный метод)
    private int ReadIntInRange(string message, int min, int max)
    {
        while (true)
        {
            Console.Write(message);

            string input = Console.ReadLine() ?? "";

            if (int.TryParse(input, out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Введите целое число от {min} до {max}.");
        }
    }

    //ввод ответа да/нет (вспомогательный метод)
    private bool ReadYesNo()
    {
        while (true)
        {
            //удаляем пробелы в начале и конце строки, переводим в нижний регистр
            string input = (Console.ReadLine() ?? "").Trim().ToLower();

            if (input == "y") return true;

            if (input == "n") return false;

            Console.Write("Введите y или n: ");
        }
    }
}
