namespace Advanced.Snake.Core;

public class SnakeBody(Dimensions size)
{
    private List<CellPosition> cells =
    [
        new(size.Height / 2, size.Width / 2 - 1),
        new(size.Height / 2, size.Width / 2),
        new(size.Height / 2, size.Width / 2 + 1),
    ];

    public Direction direction = Direction.Left;

    public void Move(bool grow)
    {
        var nextHeadPosition = GetNextHeadPosition();

        cells.Insert(0, nextHeadPosition);

        if (!grow)
        {
            cells.RemoveAt(cells.Count - 1);
        }
    }

    private bool ValidateTurn(Direction newDirection)
    {
        return direction != GetOppositeKeyDirection(newDirection);
    }

    public void TryTurn(Direction newDirection)
    {
        if (ValidateTurn(newDirection))
        {
            direction = newDirection;
        }
    }

    public bool CheckSelfCollision()
    {
        return cells.Skip(1).Contains(cells[0]);
    }

    private static Direction GetOppositeKeyDirection(Direction inputDirection)
    {
        return inputDirection switch
        {
            Direction.Left => Direction.Right,
            Direction.Right => Direction.Left,
            Direction.Down => Direction.Up,
            Direction.Up => Direction.Down,
            _ => throw new ArgumentOutOfRangeException(),
        };
    }

    private CellPosition GetNextHeadPosition()
    {
        var head = cells[0];

        return direction switch
        {
            Direction.Right => head with { X = head.X + 1 },
            Direction.Left => head with { X = head.X - 1 },
            Direction.Down => head with { Y = head.Y + 1 },
            Direction.Up => head with { Y = head.Y - 1 },
            _ => throw new ArgumentOutOfRangeException(),
        };
    }

    public IReadOnlyList<CellPosition> GetCells()
    {
        return cells;
    }
}
