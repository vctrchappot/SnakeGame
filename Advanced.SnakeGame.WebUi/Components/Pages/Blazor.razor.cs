using Advanced.SnakeGame.Core;
using Advanced.SnakeGame.Core.Enums;
using Advanced.SnakeGame.Core.Interfaces;
using Advanced.SnakeGame.Core.Models;
using Microsoft.AspNetCore.Components.Web;

namespace Advanced.SnakeGame.WebUi.Components.Pages;

public partial class Blazor : IDisplay, IInput
{
    private Game game = null!;
    private CellType[,]? currentBoard;
    private Direction? currentDirection;

    protected override void OnInitialized()
    {
        game = new Game(this, this);
    }

    private void RestartGame()
    {
        currentDirection = null;
        game.Restart();
    }

    public void DisplayBoard(Board board)
    {
        currentBoard = board.GetBoard();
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

    public Direction? ReadDirection()
    {
        return currentDirection;
    }
}