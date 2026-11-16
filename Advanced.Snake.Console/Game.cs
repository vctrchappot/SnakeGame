namespace Advanced.Snake;

public class Game
{
    public Board board;

    public Game()
    {
        StartGame();
    }

    private void StartGame()
    {
        board = new Board();

        while (true)
        {
            RenderGame();
        }
    }

    private void RenderGame() { }
}
