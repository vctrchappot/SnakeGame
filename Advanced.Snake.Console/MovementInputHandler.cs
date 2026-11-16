using static System.ConsoleKey;

namespace Advanced.Snake;

public class MovementInputHandler : IInputReader
{
    public Direction headDirection;
    private ConsoleKeyInfo input;

    public MovementInputHandler(Board board)
    {
        HandleInput();
    }

    private void HandleInput()
    {
        if (Console.KeyAvailable)
        {
            HandleDirectionChange();
        }
        else
        {
            HandleSnakeMovement();
        }
    }

    public void HandleDirectionChange()
    {
        while (Console.KeyAvailable)
        {
            input = Console.ReadKey();
            headDirection = input.Key switch
            {
                UpArrow => Direction.Up,
                RightArrow => Direction.Right,
                DownArrow => Direction.Down,
                LeftArrow => Direction.Left,
                _ => throw new IndexOutOfRangeException($"{input} is not a valid key!"),
            };
        }
    }

    private void HandleSnakeMovement()
    {
        while (!Console.KeyAvailable)
        {
            MoveSnakeForward();
        }
    }

    private static void MoveSnakeForward() { }
}
