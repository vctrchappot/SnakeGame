using Advanced.SnakeGame.Core.Enums;
using Advanced.SnakeGame.Core.Interfaces;
using Advanced.SnakeGame.Core.Models;

namespace Advanced.SnakeGame;

public class ConsoleUi : IDisplay
{
    public void DisplayBoard(Board newBoard)
    {
        Console.Clear();
        for (var y = 0; y < newBoard.Size.Height; y++)
        {
            for (var x = 0; x < newBoard.Size.Width; x++)
            {
                Console.ForegroundColor = GetCellColor(newBoard, new Position(y, x));

                Console.Write(" ■ ");
                Console.ResetColor();
            }

            Console.WriteLine();
        }
    }

    public void DisplayGameOver()
    {
        throw new NotImplementedException();
    }

    private static ConsoleColor GetCellColor(Board board, Position position)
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
