namespace Advanced.Snake.Core;

public class Game
{
    private const int TickDelayMs = 500;

    private readonly IInput input;
    private readonly IRender render;

    private readonly Board board;
    private readonly Snake snake;
    private readonly Prey prey;

    public State GameState { get; private set; } = State.Ready;
    public int Score { get; private set; }

    public Game(IInput input, IRender render)
    {
        this.input = input;
        this.render = render;

        board = new Board();
        snake = new Snake(board.Size);
        prey = new Prey(GetRandomEmptyPosition()!);

        PlaceSnakeOnBoard();
    }

    private bool IsSnakeEating()
    {
        return snake.GetCells()[0] == prey.Position;
    }

    private CellPosition? GetRandomEmptyPosition()
    {
        var emptyPositions = new List<CellPosition>();

        for (var row = 1; row < board.Size.Height - 1; row++)
        {
            for (var col = 1; col < board.Size.Width - 1; col++)
            {
                var position = new CellPosition(row, col);

                if (board.IsCellEmpty(position))
                    emptyPositions.Add(position);
            }
        }

        if (emptyPositions.Count == 0)
            return null;

        return emptyPositions[Random.Shared.Next(emptyPositions.Count)];
    }

    private bool CheckBorderCollision()
    {
        return board.IsCellOnBorder(snake.GetCells()[0]);
    }

    private void PlaceSnakeOnBoard()
    {
        foreach (var position in snake.GetCells())
        {
            board.GetBoard()[position.Y, position.X] = CellType.Snake;
        }
    }

    private void SpawnPrey()
    {
        var pos = GetRandomEmptyPosition();

        if (pos == null)
        {
            GameState = State.Won;
            return;
        }

        board.GetBoard()[pos.Y, pos.X] = CellType.Prey;
        prey.Position = pos;
    }

    public void Start()
    {
        GameState = State.Running;
        SpawnPrey();

        while (GameState == State.Running)
        {
            if (input.IsInputAvailable())
            {
                snake.TryTurn(input.ReadDirection(snake.direction));
            }

            var isEating = IsSnakeEating();

            if (!isEating)
            {
                board.CleanCell(snake.GetCells()[^1]);
            }

            snake.Move(isEating);

            if (CheckBorderCollision() || snake.CheckSelfCollision())
            {
                GameState = State.GameOver;
                break;
            }

            PlaceSnakeOnBoard();

            if (isEating)
            {
                Score++;
                SpawnPrey();
            }

            render.DisplayBoard(board);

            Thread.Sleep(TickDelayMs);
        }
    }
}
