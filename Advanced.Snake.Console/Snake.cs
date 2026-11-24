using System.Diagnostics;

namespace Advanced.Snake;

public class Snake
{
    public List<CellPosition> cells;
    private Direction headDirection;

    public Snake(int startX = 6, int startY = 6)
    {
        cells =
        [
            new CellPosition(startX, startY - 1),
            new CellPosition(startX, startY),
            new CellPosition(startX, startY + 1),
        ];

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

    public void MoveSnakeForward(bool isEating)
    {
        cells.Insert(0, GetNextHeadPosition());
        if (isEating)
        {
            cells.RemoveAt(cells.Count - 1);
        }
    }

    private bool ValidateTurn(ConsoleKeyInfo input)
    {
        return headDirection == MapKeyToDirection(input).Opposite;
    }

    public void ChangeHeadDirection()
    {
        var input = Console.ReadKey(intercept: true);

        if (!ValidateTurn(input))
        {
            headDirection = MapKeyToDirection(input).Move;
        }
    }

    private (Direction Move, Direction Opposite) MapKeyToDirection(ConsoleKeyInfo input)
    {
        var keyDirections = new Dictionary<ConsoleKey, (Direction Move, Direction Opposite)>
        {
            { ConsoleKey.W, (Direction.Up, Direction.Down) },
            { ConsoleKey.D, (Direction.Right, Direction.Left) },
            { ConsoleKey.S, (Direction.Down, Direction.Up) },
            { ConsoleKey.A, (Direction.Left, Direction.Right) },
        };

        return keyDirections[input.Key];
    }

    public CellPosition GetNextHeadPosition()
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
