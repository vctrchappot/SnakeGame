namespace Advanced.Snake;

public static class ConsoleUi
{
    public static void PrintBoard(Board board)
    {
        for (var y = 0; y < board.Size.Height; y++)
        {
            for (var x = 0; x < board.Size.Width; x++)
            {
                Console.ForegroundColor = GetCellColor(board, new CellPosition(y, x));

                Console.Write(" ■ ");
                Console.ResetColor();
            }

            Console.WriteLine();
        }
        Thread.Sleep(250);
        Console.Clear();
    }

    private static ConsoleColor GetCellColor(Board board, CellPosition position)
    {
        return board.GetCell(position.Y, position.X) switch
        {
            CellType.Empty => ConsoleColor.DarkGray,
            CellType.Border => ConsoleColor.DarkGreen,
            CellType.Snake => ConsoleColor.DarkBlue,
            CellType.Prey => ConsoleColor.DarkRed,
            _ => throw new ArgumentOutOfRangeException(nameof(position)),
        };
    }
}
