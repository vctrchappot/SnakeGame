namespace Advanced.Snake;

public class Snake
{
    public List<CellPosition> cells;
    public CellPosition nextHeadPosition;
    private Direction headDirection;

    public Snake(int startX = 6, int startY = 6)
    {
        cells =
        [
            new CellPosition(startX, startY - 1),
            new CellPosition(startX, startY),
            new CellPosition(startX, startY + 1),
        ];

        nextHeadPosition = GetNextHeadPosition();
        headDirection = GetHeadDirection();
    }

    private Direction GetHeadDirection()
    {
        if (cells[0].Y == cells[1].Y)
        {
            return cells[0].X > cells[1].X ? Direction.Right : Direction.Left;
        }
        return cells[0].Y > cells[1].Y ? Direction.Down : Direction.Up;
    }

    public void MoveSnakeForward()
    {
        cells.Insert(0, GetNextHeadPosition());
        cells.RemoveAt(cells.Count - 1);

        nextHeadPosition = GetNextHeadPosition();
    }

    public void ChangeHeadDirection()
    {
        var input = Console.ReadKey();

        headDirection = input.Key switch
        {
            ConsoleKey.W => Direction.Up,
            ConsoleKey.D => Direction.Right,
            ConsoleKey.S => Direction.Down,
            ConsoleKey.A => Direction.Left,
            _ => throw new IndexOutOfRangeException($"{input} is not a valid key!"),
        };
    }

    private CellPosition GetNextHeadPosition()
    {
        var snakeHead = cells[0];

        return headDirection switch
        {
            Direction.Right => snakeHead with { X = snakeHead.X + 1 },
            Direction.Left => snakeHead with { X = snakeHead.X - 1 },
            Direction.Down => snakeHead with { Y = snakeHead.Y + 1 },
            Direction.Up => snakeHead with { Y = snakeHead.Y - 1 },
            _ => throw new ArgumentOutOfRangeException(),
        };
    }

    public IReadOnlyList<CellPosition> GetCells()
    {
        return cells;
    }
}
