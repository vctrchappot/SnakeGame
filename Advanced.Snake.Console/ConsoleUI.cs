using Core;

namespace Advanced.Snake;

public static class ConsoleUI
{
    public static void PrintBoard(GameBoard board)
    {
        for (var y = 0; y < board.Height; y++)
        {
            for (var x = 0; x < board.Width; x++)
            {
                switch (board.GetCurrentCell(x, y))
                {
                    case CellType.Border:
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.Write("■ ");
                        Console.ResetColor();
                        break;

                    case CellType.Empty:
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.Write("■ ");
                        Console.ResetColor();
                        break;

                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            Console.WriteLine();
        }
    }
}
