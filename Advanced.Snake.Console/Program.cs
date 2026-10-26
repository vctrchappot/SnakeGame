namespace Advanced.Snake;

public static class Program
{
    public static void Main(string[] args)
    {
        var gameBoard = new GameBoard();
        ConsoleUI.PrintBoard(gameBoard);
    }
}
