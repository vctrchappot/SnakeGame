namespace Advanced.Snake;

public class GameBoard
{
    public int Width { get; } = 16;
    public int Height { get; } = 16;

    private readonly CellType[,] cells;

    public GameBoard()
    {
        cells = new CellType[Height, Width];
        InitializeCells();
        SetBorder();
    }

    private void InitializeCells()
    {
        for (var row = 0; row < Height; row++)
        {
            for (var col = 0; col < Width; col++)
            {
                cells[row, col] = CellType.Empty;
            }
        }
    }

    private void SetBorder()
    {
        for (var row = 0; row < Height; row++)
        {
            for (var col = 0; col < Width; col++)
            {
                if (
                    row == 0
                    || row == cells.GetLength(1) - 1
                    || col == 0
                    || col == cells.GetLength(0) - 1
                )
                {
                    cells[row, col] = CellType.Border;
                }
            }
        }
    }

    public CellType GetCell(int x, int y)
    {
        return cells[y, x];
    }
}
