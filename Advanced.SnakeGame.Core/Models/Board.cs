using Advanced.SnakeGame.Core.Enums;

namespace Advanced.SnakeGame.Core.Models;

public class Board
{
    public readonly Dimensions Size;
    private readonly CellType[,] cells;

    public Board(Dimensions boardSize)
    {
        Size = boardSize;
        cells = new CellType[Size.Height, Size.Width];
        SetBorder();
    }

    public CellType GetCell(Position position)
    {
        return cells[position.Y, position.X];
    }

    public CellType[,] GetBoard()
    {
        return cells;
    }

    public Position? GetRandomEmptyPosition()
    {
        var emptyPositions = new List<Position>();

        for (var row = 1; row < Size.Height - 1; row++)
        {
            for (var col = 1; col < Size.Width - 1; col++)
            {
                var position = new Position(row, col);

                if (IsCellEmpty(position))
                    emptyPositions.Add(position);
            }
        }

        return emptyPositions.Count == 0 ? null : emptyPositions[Random.Shared.Next(emptyPositions.Count)];
    }

    public void CleanCell(Position cell)
    {
        cells[cell.Y, cell.X] = CellType.Empty;
    }

    public bool CheckBorderCollision(Position headPos)
    {
        return IsCellOnBorder(headPos);
    }

    private void SetBorder()
    {
        for (var y = 0; y < Size.Height; y++)
        {
            for (var x = 0; x < Size.Width; x++)
            {
                if (IsCellOnBorder(new Position(y, x)))
                {
                    cells[y, x] = CellType.Border;
                }
            }
        }
    }

    private bool IsCellOnBorder(Position position)
    {
        return position.Y == 0
            || position.Y == Size.Height - 1
            || position.X == 0
            || position.X == Size.Width - 1;
    }

    private bool IsCellEmpty(Position position)
    {
        return cells[position.Y, position.X] == CellType.Empty;
    }
}
