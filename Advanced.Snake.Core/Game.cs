using System.Timers;
using Timer = System.Timers.Timer;

namespace Advanced.Snake.Core;

public class Game
{
    private const int TickDelayMs = 500;

    private readonly Timer gameTimer;

    private readonly IInput input;
    private readonly IDisplay display;

    public readonly SnakeBody Snake;
    private readonly Board board;
    private Prey? prey;

    public State GameState { get; private set; } = State.Ready;
    public int Score { get; private set; }

    public Game(IInput input, IDisplay display)
    {
        this.input = input;
        this.display = display;

        board = new Board();
        Snake = new SnakeBody(board.Size);
        
        gameTimer = new Timer(TickDelayMs);
        gameTimer.Elapsed += Tick;
        gameTimer.AutoReset = true;

        PlaceSnakeOnBoard();
        SpawnPrey();

        display.DisplayBoard(board);
    }

    private bool IsSnakeEating()
    {
        return Snake.GetNextHeadPosition() == prey?.Position;
    }

    private Position? GetRandomEmptyPosition()
    {
        var emptyPositions = new List<Position>();

        for (var row = 1; row < board.Size.Height - 1; row++)
        {
            for (var col = 1; col < board.Size.Width - 1; col++)
            {
                var position = new Position(row, col);

                if (board.IsCellEmpty(position))
                    emptyPositions.Add(position);
            }
        }

        return emptyPositions.Count == 0 ? null : emptyPositions[Random.Shared.Next(emptyPositions.Count)];
    }

    public void TogglePause()
    {
        switch (GameState)
        {
            case State.Running:
                GameState = State.Paused;
                gameTimer.Stop();
                break;
            case State.Paused:
                GameState = State.Running;
                gameTimer.Start();
                break;
        }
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

    private bool CheckBorderCollision()
    {
        return board.IsCellOnBorder(Snake.GetCells()[0]);
    }

    private void PlaceSnakeOnBoard()
    {
        foreach (var position in Snake.GetCells())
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

    private void Tick(object? sender, ElapsedEventArgs elapsedEventArgs)
    {
        if (GameState != State.GameOver)
        {
            Snake.Turn(input.ReadDirection());

            var isEating = IsSnakeEating();

            if (!isEating)
            {
                board.CleanCell(Snake.GetCells()[^1]);
            }

            Snake.Move(isEating);

            if (CheckBorderCollision() || Snake.CheckSelfCollision())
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
    }
    
    public void Start()
    {
        GameState = State.Running;
        gameTimer.Start();
    }

    public void End()
    {
        gameTimer.Stop();
        gameTimer.Dispose();
        GameState = State.GameOver;
        display.DisplayGameOver();
    }
}
