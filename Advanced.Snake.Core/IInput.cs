namespace Advanced.Snake.Core;

public interface IInput
{
    Direction ReadDirection(Direction currentDirection);
    bool IsInputAvailable();
}
