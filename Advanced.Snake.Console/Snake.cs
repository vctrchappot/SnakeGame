namespace Advanced.Snake;

public class Snake
{
    private IList<SnakePosition> snakeCells = null!;

    public Snake(CellType[,] board)
    {
        InitializeSnake(board);
    }

    private void InitializeSnake(CellType[,] board)
    {
        var centerY = board.GetLength(0) / 2;
        var centerX = board.GetLength(1) / 2;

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
