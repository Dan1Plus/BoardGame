namespace BoardGame.Core;

//интерфейс для сохранения игры
public interface IGameStorage
{
    //метод сохранения
    void Save(GameState state, string path);
    //метод загрузки из сохранения
    GameState Load(string path);
}