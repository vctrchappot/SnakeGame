using Advanced.SnakeGame.Core.Enums;

namespace Advanced.SnakeGame.Core.Interfaces;

public interface IInput
{
    Direction? ReadDirection();
}
