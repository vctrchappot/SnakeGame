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

    private Direction GetSnakeHeadDirection()
    {
        if (snakeCells[0].Y == snakeCells[1].Y)
        {
            return snakeCells[0].X > snakeCells[1].X ? Direction.Right : Direction.Left;
        }

        return snakeCells[0].Y > snakeCells[1].Y ? Direction.Down : Direction.Up;
    }

    private void WriteSnake(CellType[,] board)
    {
        foreach (var position in snakeCells)
        {
            board[position.Y, position.X] = CellType.Snake;
        }
    }
}
