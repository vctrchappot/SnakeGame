namespace Core;

public class Board
{
    public int Width { get; } = 16;
    public int Height { get; } = 16;

    public readonly BoardCell[,] board;

    public Board()
    {
        board = new BoardCell[Height, Width];
        CreateEmptyBoard();
    }

    private void CreateEmptyBoard()
    {
        for (var row = 0; row < Height; row++)
        {
            for (var col = 0; col < Width; col++)
            {
                board[row, col] = BoardCell.None;
            }
        }
    }

    private void SetBoardBorders()
    {
        for (var row = 0; row < Height; row++)
        {
            for (var col = 0; col < Width; col++)
            {
                if (
                    row == 0
                    || row == board.GetLength(1) - 1
                    || col == 0
                    || col == board.GetLength(0) - 1
                )
                {
                    board[row, col] = BoardCell.Border;
                }
            }
        }
    }

    // public static void PrintBoard(Board board)
    // {
    //     for (var y = 0; y < board.Height; y++)
    //     {
    //         for (var x = 0; x < board.Width; x++)
    //         {
    //             switch (board) { }
    //         }
    //     }
    // }

    public BoardCell GetCurrentCell(int x, int y)
    {
        return board[y, x];
    }
}
