using Advanced.SnakeGame.Core.Models;

namespace Advanced.SnakeGame.Tests;

public class CheckBorderCollision
{
    [Fact]
    public void ReturnsTrue_WhenPositionHitsBorder()
    {
        // Arrange
        var board = new Board(new Dimensions(Height: 3, Width: 3));
        var position = new Position(0, 0);

        // Act
        var hasCollided = board.CheckBorderCollision(position);

        // Assert
        Assert.True(hasCollided);
    }
        
    [Fact]
    public void ReturnsFalse_WhenPositionDoesNotHitBorder()
    {
        // Arrange
        var board = new Board(new Dimensions(Height: 3, Width: 3));
        var position = new Position(1, 1);

        // Act
        var hasCollided = board.CheckBorderCollision(position);

        // Assert
        Assert.False(hasCollided);
    }
}