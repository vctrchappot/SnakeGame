using Advanced.Snake.Core;

namespace Advanced.Snake.WebUi.Services;

public class WebInput : IInput
{
    public Direction ReadDirection(Direction currentDirection)
    {
        return Direction.Down;
    }

    public bool IsInputAvailable()
    {
        return true;
    }
}