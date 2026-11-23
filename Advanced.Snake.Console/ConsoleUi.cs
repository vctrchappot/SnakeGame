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

        Thread.Sleep(500);
        Console.Clear();
    }

    private static ConsoleColor GetCellColor(Board board, CellPosition position)
    {
        return board.GetCell(position) switch
        {
            CellType.Empty => ConsoleColor.DarkGray,
            CellType.Border => ConsoleColor.DarkGreen,
            CellType.Snake => ConsoleColor.Blue,
            CellType.Prey => ConsoleColor.DarkRed,
            _ => throw new ArgumentOutOfRangeException(nameof(position)),
        };
    }
}
