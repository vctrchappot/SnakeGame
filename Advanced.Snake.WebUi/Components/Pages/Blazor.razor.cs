using Advanced.Snake.Core;
using Microsoft.AspNetCore.Components.Web;

namespace Advanced.Snake.WebUi.Components.Pages;

public partial class Blazor : IDisplay, IInput
{
    private Game? game;
    private CellType[,]? currentBoard;
    private Direction currentDirection = SnakeBody.StartDirection;

    protected override void OnAfterRender(bool firstRender)
    {
        if (!firstRender)
            return;

        game = new Game(this, this);
        StateHasChanged();
    }

    public void RestartGame()
    {
        game = new Game(this, this);
    }

    public void DisplayBoard(Board board)
    {
        currentBoard = (CellType[,])board.GetBoard().Clone();
        InvokeAsync(StateHasChanged);
    }

    public void DisplayGameOver()
    {
        InvokeAsync(StateHasChanged);
    }

    private void OnKeyDown(KeyboardEventArgs eventArgs)
    {
        currentDirection = eventArgs.Key.ToLowerInvariant() switch
        {
            "a" or "arrowleft"  => Direction.Left,
            "w" or "arrowup"    => Direction.Up,
            "s" or "arrowdown"  => Direction.Down,
            "d" or "arrowright" => Direction.Right,
            _                   => currentDirection
        };
    }

    private int GetScore()
    {
        return game.Score;
    }

    public Direction ReadDirection()
    {
        return currentDirection;
    }
}