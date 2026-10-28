namespace Advanced.Snake;

public class Board
{
    public readonly int Width = 15;
    public readonly int Height = 15;

    public readonly CellType[,] boardCells;
    public Snake snake = null!;

    public Board()
    {
        boardCells = new CellType[Height, Width];
        InitializeBoard();
    }

    private void InitializeBoard()
    {
        InitializeCells();
        snake = new Snake(Width, Height, boardCells);
        SetBorder();
    }

    private void InitializeCells()
    {
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                boardCells[y, x] = CellType.Empty;
            }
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
                    boardCells[y, x] = CellType.Border;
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
        return boardCells[y, x];
    }

    public CellType[,] GetBoard()
    {
        return boardCells;
    }
}
