namespace Advanced.Snake.Core;

public class Board
{
    public readonly Dimensions Size = new(17, 13);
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
                if (IsCellOnBorder(new CellPosition(y, x)))
                {
                    cells[y, x] = CellType.Border;
                }
            }
        }
    }

    public void CleanCell(CellPosition cell)
    {
        cells[cell.Y, cell.X] = CellType.Empty;
    }

    public bool IsCellOnBorder(CellPosition position)
    {
        return position.Y == 0
            || position.Y == Size.Height - 1
            || position.X == 0
            || position.X == Size.Width - 1;
    }

    public bool IsCellEmpty(CellPosition position)
    {
        return cells[position.Y, position.X] == CellType.Empty;
    }

    public CellType GetCell(CellPosition position)
    {
        return cells[position.Y, position.X];
    }

    public CellType[,] GetBoard()
    {
        return cells;
    }
}
