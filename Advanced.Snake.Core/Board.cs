namespace Core;

public class Board
{
    public int width = 16;
    public int height = 16;
    public Cell Cell = Cell.None;

    public Board()
    {
        var board = new Cell[16, 16];
        for (var y = 0; y < 16; y++)
        {
            for (var x = 0; x < 16; x++)
            {
                board[y, x] = Cell.None;
            }
        }
    }
}
