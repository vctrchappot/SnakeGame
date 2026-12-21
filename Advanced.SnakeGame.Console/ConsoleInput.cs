using Advanced.SnakeGame.Core;

namespace Advanced.SnakeGame;

public class ConsoleInput : IInput
{
    private Direction lastDirection = Core.Snake.StartDirection;
    
    public Direction ReadDirection()
    {
        if (Console.KeyAvailable)
        {
            var input = Console.ReadKey(intercept: true);

            lastDirection = input.Key switch
            {
                ConsoleKey.W => Direction.Up,
                ConsoleKey.D => Direction.Right,
                ConsoleKey.S => Direction.Down,
                ConsoleKey.A => Direction.Left,
                _ => lastDirection
            };
        }

        return lastDirection;
    }
}
