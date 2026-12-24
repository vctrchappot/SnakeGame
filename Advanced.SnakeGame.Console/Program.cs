using Advanced.SnakeGame.Core;

namespace Advanced.SnakeGame;

public static class Program
{
    public static void Main()
    {
        var game = new Game(new ConsoleInput(), new ConsoleUi());
        game.Start();
    }
}
