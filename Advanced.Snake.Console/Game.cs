namespace Advanced.Snake;

public class Game
{
    public Board board;
    private Snake snake;
    private bool gameOver;

    public Game()
    {
        board = new Board();
        snake = new Snake();

        WriteSnake();
    }

    private void MoveForward()
    {
        if (!board.IsCellOnBorder(snake.nextHeadPosition))
        {
            board.CleanCell(snake.cells[^1]);
            snake.MoveSnakeForward();
            WriteSnake();
            ConsoleUi.PrintBoard(board);
            Console.Clear();
        }
        else
        {
            gameOver = true;
            Console.Clear();
            Console.WriteLine("Game Over!");
        }
    }

    private void WriteSnake()
    {
        foreach (var position in snake.GetCells())
        {
            board.GetBoard()[position.Y, position.X] = CellType.Snake;
        }
    }

    private void ChangeSnakeDirection()
    {
        snake.ChangeHeadDirection();
    }

    public void Start()
    {
        gameOver = false;

        while (!gameOver)
        {
            if (Console.KeyAvailable)
            {
                ChangeSnakeDirection();
            }
            else
            {
                MoveForward();
            }
        }
    }
}
