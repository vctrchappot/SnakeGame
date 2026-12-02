using Advanced.Snake.Core;

namespace Advanced.Snake;

public class ConsoleUi : IRender
{
    public void DisplayBoard(Board board)
    {
        Console.Clear();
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
