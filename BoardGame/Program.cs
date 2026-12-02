using BoardGame;
using BoardGame.Core;

namespace BoardGame;

//класс запуска игры
internal class Program
{
    static void Main(string[] args)
    {
        var menu = new ConsoleMenu();
        var renderer = new ConsoleRender();
        var storage = new JsonGameStorage();

        var app = new GameApp(menu, renderer, storage);

        renderer.ShowApplicationBanner();
        app.Run();
    }
}