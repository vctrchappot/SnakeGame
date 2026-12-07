using System.Timers;
using Timer = System.Timers.Timer;

namespace Advanced.Snake.Core;

public class Game
{
    private const int TickDelayMs = 500;

    private readonly Timer aTimer;

    private readonly IInput input;
    private readonly IRender render;

    private readonly Board board;
    private readonly SnakeBody snake;
    private Prey? prey;

    public State GameState { get; private set; } = State.Ready;
    private int Score { get; set; }

    public Game(IInput input, IRender render)
    {
        this.input = input;
        this.render = render;

        board = new Board();
        snake = new SnakeBody(board.Size);
        
        aTimer = new Timer(TickDelayMs);
        aTimer.Elapsed += Tick;
        aTimer.AutoReset = true;

        PlaceSnakeOnBoard();
        SpawnPrey();
    }

    private bool IsSnakeEating()
    {
        return snake.GetCells()[0] == prey?.Position;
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

        return emptyPositions.Count == 0 ? null : emptyPositions[Random.Shared.Next(emptyPositions.Count)];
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
        prey = new Prey(pos);
    }

    public void Tick(object? sender, ElapsedEventArgs elapsedEventArgs)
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
            return;
        }

        PlaceSnakeOnBoard();

        if (isEating)
        {
            Score++;
            SpawnPrey();
        }

        render.DisplayBoard(board);
    }

    public void Start()
    {
        GameState = State.Running;
        aTimer.Start();
    }
}
