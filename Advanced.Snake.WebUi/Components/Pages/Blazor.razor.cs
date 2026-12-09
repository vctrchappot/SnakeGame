using Advanced.Snake.Core;
using Microsoft.AspNetCore.Components.Web;

namespace Advanced.Snake.WebUi.Components.Pages;

public partial class Blazor : IDisplay, IInput
{
    private Game game;
    private Board? currentBoard;
    private Direction currentDirection;
    private Position headPosition;
    
    protected override void OnAfterRender(bool firstRender)
    {
        if (!firstRender)
            return;

        game = new Game(this, this);
        game.Start();
    }

    public void DisplayBoard(Board board)
    {
        currentBoard = board;
        InvokeAsync(StateHasChanged);
    }
    
    private void OnKeyDown(KeyboardEventArgs eventArgs)
    {
        Console.WriteLine("INPUT ERKANNT !");
        currentDirection = eventArgs.Key.ToLowerInvariant() switch
        {
            "w" or "arrowup"    => Direction.Up,
            "a" or "arrowleft"  => Direction.Left,
            "s" or "arrowdown"  => Direction.Down,
            "d" or "arrowright" => Direction.Right,
            _                   => currentDirection
        };
    }

    private Position GetSnakeHeadPosition()
    {
        return game.Snake.GetCells()[0];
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