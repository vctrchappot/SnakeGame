using Advanced.SnakeGame.Core.Enums;

namespace Advanced.SnakeGame.Core.Models;

public class Snake(Direction startDirection, List<Position> cells)
{
    public Position Head => cells[0];
    public int Length => cells.Count;

    public Direction Direction { get; private set; } = startDirection;
    private bool shouldGrow;

    public bool TryTurn(Direction newDirection)
    {
        if (ValidateTurn(newDirection))
        {
            Direction = newDirection;
            return true;
        }

        return false;
    }

    public void Grow()
    {
        shouldGrow = true;
    }

    public void Move()
    {
        cells.Insert(0, GetNextHeadPosition());

        if (!shouldGrow && cells.Count > 1)
        {
            cells.RemoveAt(cells.Count - 1);
        }

        shouldGrow = false;
    }

    public bool IsEating(Position preyPos)
    {
        return GetNextHeadPosition() == preyPos;
    }

    public bool CheckSelfCollision()
    {
        return cells.Skip(1).Contains(cells[0]);
    }

    public IReadOnlyList<Position> GetCells()
    {
        return cells;
    }

    private bool ValidateTurn(Direction newDirection)
    {
        return Direction != GetOppositeKeyDirection(newDirection);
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

    private Position GetNextHeadPosition()
    {
        return Direction switch
        {
            Direction.Right => Head with { X = Head.X + 1 },
            Direction.Left => Head with { X = Head.X - 1 },
            Direction.Down => Head with { Y = Head.Y + 1 },
            Direction.Up => Head with { Y = Head.Y - 1 },
            _ => throw new ArgumentOutOfRangeException(),
        };
    }
}
