namespace Advanced.Snake.Core;

public class Board
{
    public readonly Dimensions Size = new(15, 15);
    private readonly CellType[,] cells;

    public Board()
    {
        cells = new CellType[Size.Height, Size.Width];
        SetBorder();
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

    public void CleanCell(Position cell)
    {
        cells[cell.Y, cell.X] = CellType.Empty;
    }

    public bool IsCellOnBorder(Position position)
    {
        return position.Y == 0
            || position.Y == Size.Height - 1
            || position.X == 0
            || position.X == Size.Width - 1;
    }

    public bool IsCellEmpty(Position position)
    {
        return cells[position.Y, position.X] == CellType.Empty;
    }

    public CellType GetCell(Position position)
    {
        return cells[position.Y, position.X];
    }

    public CellType[,] GetBoard()
    {
        return cells;
    }
}
