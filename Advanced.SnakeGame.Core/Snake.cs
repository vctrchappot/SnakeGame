namespace Advanced.SnakeGame.Core;

public class Snake(Dimensions size)
{
    private readonly List<Position> cells =
    [
        new(size.Height / 2, size.Width / 2 - 1),
        new(size.Height / 2, size.Width / 2),
        new(size.Height / 2, size.Width / 2 + 1),
    ];

    public const Direction StartDirection = Direction.Left;
    public Position Head => cells[0];
    public int Length => cells.Count;
    
    private Direction direction = StartDirection;

    public void Move(bool grow)
    {
        var nextHeadPosition = GetNextHeadPosition();

        cells.Insert(0, nextHeadPosition);

        if (grow)
        {
            return;
        }
        
        cells.RemoveAt(cells.Count - 1);
    }

    private bool ValidateTurn(Direction newDirection)
    {
        return direction != GetOppositeKeyDirection(newDirection);
    }

    public void Turn(Direction newDirection)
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

    public Position GetNextHeadPosition()
    {
        return direction switch
        {
            Direction.Right => Head with { X = Head.X + 1 },
            Direction.Left => Head with { X = Head.X - 1 },
            Direction.Down => Head with { Y = Head.Y + 1 },
            Direction.Up => Head with { Y = Head.Y - 1 },
            _ => throw new ArgumentOutOfRangeException(),
        };
    }

    public IReadOnlyList<Position> GetCells()
    {
        return cells;
    }
}
