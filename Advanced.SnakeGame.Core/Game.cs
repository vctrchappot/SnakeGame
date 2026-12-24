using System.Timers;
using Advanced.SnakeGame.Core.Enums;
using Advanced.SnakeGame.Core.Interfaces;
using Advanced.SnakeGame.Core.Models;
using Timer = System.Timers.Timer;

namespace Advanced.SnakeGame.Core;

public class Game
{
    private const int TickDelayMs = 500;

    private readonly Timer gameTimer;
    private readonly IInput input;
    private readonly IDisplay display;

    private Snake snake = null!;
    private Board board = null!;
    private Prey? prey;

    public State GameState { get; private set; } = State.Ready;
    public int Score { get; private set; }

    public Game(IInput input, IDisplay display)
    {
        this.input = input;
        this.display = display;

        gameTimer = new Timer(TickDelayMs);
        gameTimer.Elapsed += Tick;
        gameTimer.AutoReset = true;

        SetUpRound();
    }

    public void Start()
    {
        GameState = State.Running;
        gameTimer.Start();
    }

    public void ToggleGameState()
    {
        switch (GameState)
        {
            case State.Ready:
            case State.Paused:
                Start();
                break;

            case State.Running:
                GameState = State.Paused;
                gameTimer.Stop();
                break;
        }
    }

    public void Restart()
    {
        gameTimer.Stop();
        SetUpRound();
        Start();
    }

    private void SetUpRound()
    {
        Score = 0;
        snake.Direction =
        InitializeBoard();
        InitializeSnake();
        SpawnPrey();
        
        display.DisplayBoard(board);
    }

    private void InitializeBoard()
    {
        board = new Board(new Dimensions(15, 15));
    }

    private void InitializeSnake()
    {
        var midY = board.Size.Height / 2;
        var midX = board.Size.Width / 2;

        snake = new Snake(Direction.Left, [
            new Position(midY, midX - 1),
            new Position(midY, midX),
            new Position(midY, midX + 1)
        ]);

        PlaceSnakeOnBoard();
    }

    private void Tick(object? sender, ElapsedEventArgs e)
    {
        if (GameState == State.GameOver) return;

        if (input.ReadDirection() is { } newDirection)
        {
            snake.TryTurn(newDirection);
        }

        if (snake.IsEating(prey!.Position))
        {
            snake.Grow();
            Score++;
            SpawnPrey();
        }
        else
        {
            board.CleanCell(snake.GetCells()[^1]);
        }

        snake.Move();

        if (HasCollision())
        {
            End();
            return;
        }

        PlaceSnakeOnBoard();
        display.DisplayBoard(board);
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

    private bool HasCollision() =>
        board.CheckBorderCollision(snake.Head) || snake.CheckSelfCollision();

    private void End()
    {
        gameTimer.Stop();
        GameState = State.GameOver;
        display.DisplayGameOver();
    }
}