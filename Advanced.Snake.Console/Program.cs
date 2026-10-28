namespace Advanced.Snake;

public static class Program
{
    public static void Main(string[] args)
    {
        var game = new Game();
        ConsoleUI.PrintBoard(game.board);
    }
}
