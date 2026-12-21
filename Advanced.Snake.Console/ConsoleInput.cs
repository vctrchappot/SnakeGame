using Advanced.Snake.Core;

namespace Advanced.Snake;

public class ConsoleInput : IInput
{
    public Direction ReadDirection(Direction currentDirection)
    {
        var input = Console.ReadKey(intercept: true);

        return input.Key switch
        {
            ConsoleKey.W => Direction.Up,
            ConsoleKey.D => Direction.Right,
            ConsoleKey.S => Direction.Down,
            ConsoleKey.A => Direction.Left,
            _ => currentDirection,
        };
    }

    public bool IsInputAvailable()
    {
        return Console.KeyAvailable;
    }
}
