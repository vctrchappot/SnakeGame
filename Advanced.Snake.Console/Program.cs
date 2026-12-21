using Advanced.Snake.Core;

namespace Advanced.Snake;

public static class Program
{
    public static void Main()
    {
        var game = new Game(new ConsoleInput(), new ConsoleUi());
        game.Start();
    }
}
