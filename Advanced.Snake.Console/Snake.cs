namespace Advanced.Snake;

public class Snake
{
    private IList<SnakePosition> snakeCells = null!;

    public Snake(int height, int width, CellType[,] board)
    {
        InitializeSnake(height, width, board);
    }

    private void InitializeSnake(int height, int width, CellType[,] board)
    {
        var centerY = height / 2;
        var centerX = width / 2;

        snakeCells = new List<SnakePosition>
        {
            new(centerY, centerX - 1),
            new(centerY, centerX),
            new(centerY, centerX + 1),
        };

        WriteSnake(board);
    }

    private void WriteSnake(CellType[,] board)
    {
        foreach (var position in snakeCells)
        {
            board[position.Y, position.X] = CellType.Snake;
        }
    }
}
