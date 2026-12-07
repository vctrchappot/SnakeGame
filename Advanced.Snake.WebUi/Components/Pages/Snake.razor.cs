using Advanced.Snake.Core;
using Advanced.Snake.WebUi.Services;

namespace Advanced.Snake.WebUi.Components.Pages;

public partial class Snake : IRender
{
    private Board? currentBoard;
    
    protected override void OnInitialized() 
    {
        var game = new Game(new WebInput(), this);
        game.Start();
    }

    public void DisplayBoard(Board board)
    {
        currentBoard = board;
        InvokeAsync(StateHasChanged);
    }
}