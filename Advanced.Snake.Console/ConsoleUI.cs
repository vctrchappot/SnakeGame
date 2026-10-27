namespace Advanced.Snake;

public static class ConsoleUI
{
    public static void PrintBoard(GameBoard board)
    {
        for (var y = 0; y < board.Height; y++)
        {
            for (var x = 0; x < board.Width; x++)
            {
                switch (board.GetCell(x, y))
                {
                    case CellType.Border:
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        break;

                    case CellType.Empty:
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        break;

                    case CellType.Snake:
                        Console.ForegroundColor = ConsoleColor.DarkBlue;
                        break;

                    default:
                        throw new ArgumentOutOfRangeException();
                }

                Console.Write("■  ");
                Console.ResetColor();
            }

            Console.WriteLine();
        }
    }
}
