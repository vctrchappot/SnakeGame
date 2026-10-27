namespace Advanced.Snake;

public class GameBoard
{
    public int Width { get; } = 15;
    public int Height { get; } = 15;

    private readonly CellType[,] cells;
    private IList<SnakePositions> snakeCells = null!;

    public GameBoard()
    {
        cells = new CellType[Height, Width];
        InitializeGame();
    }

    private void InitializeGame()
    {
        InitializeCells();
        InitializeSnake();
        SetBorder();
    }

    private void InitializeSnake()
    {
        var centerX = Width / 2;
        var centerY = Height / 2;

        snakeCells = new List<SnakePositions>
        {
            new SnakePositions(centerY, centerX + 1),
            new SnakePositions(centerY, centerX),
            new SnakePositions(centerY, centerX - 1),
        };

        WriteSnake();
    }

    private void WriteSnake()
    {
        foreach (var positions in snakeCells)
        {
            cells[positions.y, positions.x] = CellType.Snake;
        }
    }

    private void InitializeCells()
    {
        for (var height = 0; height < Height; height++)
        {
            for (var width = 0; width < Width; width++)
            {
                cells[height, width] = CellType.Empty;
            }
        }
    }

    private void SetBorder()
    {
        for (var row = 0; row < Height; row++)
        {
            for (var col = 0; col < Width; col++)
            {
                if (IsCellOnBorder(row, col))
                {
                    cells[row, col] = CellType.Border;
                }
            }
        }
    }

    private bool IsCellOnBorder(int row, int col)
    {
        if (row == 0 || col == cells.GetLength(1) - 1 || col == 0 || row == cells.GetLength(0) - 1)
        {
            return true;
        }

        return false;
    }

    public CellType GetCell(int x, int y)
    {
        return cells[y, x];
    }
}
