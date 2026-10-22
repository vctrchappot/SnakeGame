using Core;

namespace Advanced.Snake;

public static class Program
{
    public static void Main(string[] args)
    {
        var cells = new GameBoard();
        ConsoleUI.PrintBoard(cells);
    }
}
