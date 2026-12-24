using Advanced.SnakeGame.Core.Models;

namespace Advanced.SnakeGame.Core.Interfaces;

public interface IDisplay
{
    void DisplayBoard(Board newBoard);
    void DisplayGameOver();
}
