namespace Advanced.Snake;

public static class ConsoleUI
{
    public static void PrintBoard(GameBoard board)
    {
        for (var y = 0; y < board.Height; y++)
        {
            for (var x = 0; x < board.Width; x++)
            {
                Console.ForegroundColor = board.GetCell(y, x) switch
                {
                    CellType.Empty => ConsoleColor.DarkGray,
                    CellType.Border => ConsoleColor.DarkGreen,
                    CellType.Snake => ConsoleColor.DarkBlue,

                    _ => throw new ArgumentOutOfRangeException(),
                };

                Console.Write(" ■ ");
                Console.ResetColor();
            }

            Console.WriteLine();
        }
    }
}
