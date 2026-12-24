using System.Timers;
using Timer = System.Timers.Timer;

namespace Advanced.SnakeGame.Core;

public class Game
{
    private const int TickDelayMs = 500;

    private readonly Timer gameTimer;

    private readonly IInput input;
    private readonly IDisplay display;

    private readonly Snake snake;
    private readonly Board board;
    private Prey? prey;

    public State GameState { get; private set; } = State.Ready;
    public int Score { get; private set; }

    public Game(IInput input, IDisplay display)
    {
        this.input = input;
        this.display = display;
        
        board = new Board(new Dimensions(15, 15));
        
        var midY = board.Size.Height / 2;
        var midX = board.Size.Width / 2;
        
        snake = new Snake(
            board.Size,
            new Position(midY, midX - 1),
            new Position(midY, midX),
            new Position(midY, midX + 1)
        );
        
        gameTimer = new Timer(TickDelayMs);
        gameTimer.Elapsed += Tick;
        gameTimer.AutoReset = true;

        PlaceSnakeOnBoard();
        SpawnPrey();

        display.DisplayBoard(board);
    }

    public void ToggleGameState()
    {
        switch (GameState)
        {
            case State.Ready:
                GameState = State.Running;
                gameTimer.Start();
                break;

            case State.Running:
                GameState = State.Paused;
                gameTimer.Stop();
                break;

            case State.Paused:
                GameState = State.Running;
                gameTimer.Start();
                break;

            case State.GameOver:
                GameState = State.Running;
                gameTimer.Start();
                break;
        }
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
        var pos = board.GetRandomEmptyPosition();

        if (pos == null)
        {
            GameState = State.Won;
            return;
        }

        board.GetBoard()[pos.Y, pos.X] = CellType.Prey;
        prey = new Prey(pos);
    }

    private void Tick(object? sender, ElapsedEventArgs e)
    {
        if (GameState == State.GameOver) return;

        if (input.ReadDirection() is { } newDirection)
        {
            snake.Turn(newDirection);
        }

        var isEating = prey is not null && snake.IsSnakeEating(prey.Position);

        if (!isEating)
        {
            board.CleanCell(snake.GetCells()[^1]);
        }

        snake.Move(isEating);

        if (board.CheckBorderCollision(snake.Head) || snake.CheckSelfCollision())
        {
            End();
            return;
        }

        PlaceSnakeOnBoard();

        if (isEating)
        {
            Score++;
            SpawnPrey();
        }

        display.DisplayBoard(board);
    }
    
    public void Start()
    {
        GameState = State.Running;
        gameTimer.Start();
    }

    private void End()
    {
        gameTimer.Stop();
        gameTimer.Dispose();
        GameState = State.GameOver;
        display.DisplayGameOver();
    }
}
