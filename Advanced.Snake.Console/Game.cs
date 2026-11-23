namespace Advanced.Snake;

public class Game
{
    public Board board;
    private Snake snake;
    private bool gameOver;
    private CellPosition lastPreyPosition;

    public Game()
    {
        board = new Board();
        snake = new Snake();

        WriteSnake();
    }

    private void MoveForward()
    {
        if (!board.IsCellOnBorder(snake.GetNextHeadPosition()))
        {
            board.CleanCell(snake.cells[^1]);

            if (board.GetCell(snake.GetNextHeadPosition()) == CellType.Prey)
            {
                snake.MoveSnakeForward(false);
            }
            else
            {
                snake.MoveSnakeForward(true);
            }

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

    private void SpawnPrey()
    {
        while (true)
        {
            var position = new CellPosition(
                Random.Shared.Next(1, board.Size.Height - 1),
                Random.Shared.Next(1, board.Size.Width - 1)
            );

            if (board.IsCellEmpty(position))
            {
                board.GetBoard()[position.Y, position.X] = CellType.Prey;
            }
            else
            {
                continue;
            }

            break;
        }
    }

    private bool isNextCellPrey()
    {
        if (
            board.GetBoard()[snake.GetNextHeadPosition().Y, snake.GetNextHeadPosition().X]
            == CellType.Prey
        )
        {
            lastPreyPosition = snake.GetNextHeadPosition();
            return true;
        }

        return false;
    }

    public void Start()
    {
        gameOver = false;
        SpawnPrey();

        while (!gameOver)
        {
            if (Console.KeyAvailable)
            {
                ChangeSnakeDirection();
            }

            bool isEating = isNextCellPrey();

            if (isEating)
            {
                SpawnPrey();
            }

            MoveForward();
        }
    }
}
