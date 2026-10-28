using static System.ConsoleKey;

namespace Advanced.Snake;

public class MovementInput : IInputReader
{
    public Direction headDirection;
    private ConsoleKeyInfo input = Console.ReadKey();

    public void ReadInput()
    {
        while (!Console.KeyAvailable)
        {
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

    public void MoveSnake() { }
}
