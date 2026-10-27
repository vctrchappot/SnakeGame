namespace Advanced.Snake;

public class GameBoard
{
    public readonly int Width = 15;
    public readonly int Height = 15;

    private readonly CellType[,] cells;
    private IList<SnakePosition> snakeCells = null!;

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

    private void InitializeCells()
    {
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                cells[y, x] = CellType.Empty;
            }
        }
    }

    private void InitializeSnake()
    {
        var centerY = Height / 2;
        var centerX = Width / 2;

        snakeCells = new List<SnakePosition>
        {
            new(centerY, centerX - 1),
            new(centerY, centerX),
            new(centerY, centerX + 1),
        };

        WriteSnake();
    }

    private void WriteSnake()
    {
        foreach (var position in snakeCells)
        {
            cells[position.Y, position.X] = CellType.Snake;
        }
    }

    private void SetBorder()
    {
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                if (IsCellOnBorder(y, x))
                {
                    cells[y, x] = CellType.Border;
                }
            }
        }
    }

    private bool IsCellOnBorder(int y, int x)
    {
        return y == 0 || y == Height - 1 || x == 0 || x == Width - 1;
    }

    public CellType GetCell(int y, int x)
    {
        return cells[y, x];
    }
}
