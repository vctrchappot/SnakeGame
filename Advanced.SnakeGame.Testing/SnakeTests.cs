using Advanced.SnakeGame.Core;

namespace Advanced.SnakeGame.Testing;

public class SnakeTests
{
    [Test]
    public void Move_WhenDirectionIsUp_HeadMovesOneCellUp()
    {
        // Arrange
        var snake = new Snake(new Dimensions(Height: 10, Width: 10));
        snake.Turn(Direction.Up);
        var headBefore = snake.Head;

        // Act
        snake.Move(false);

        // Assert
        Assert.That(snake.Head, Is.EqualTo(headBefore with { Y = headBefore.Y - 1 }));
    }
    
    [Test]
    public void Move_WhenDirectionIsDown_HeadMovesOneCellDown()
    {
        // Arrange
        var snake = new Snake(new Dimensions(Height: 10, Width: 10));
        snake.Turn(Direction.Down);
        var headBefore = snake.Head;

        // Act
        snake.Move(false);

        // Assert
        Assert.That(snake.Head, Is.EqualTo(headBefore with { Y = headBefore.Y + 1 }));
    }
    
    [Test]
    public void Move_WhenDirectionIsLeft_HeadMovesOneCellLeft()
    {
        // Arrange
        var snake = new Snake(new Dimensions(Height: 10, Width: 10));
        snake.Turn(Direction.Left);
        var headBefore = snake.Head;

        // Act
        snake.Move(false);

        // Assert
        Assert.That(snake.Head, Is.EqualTo(headBefore with { X = headBefore.X - 1 }));
    }
    
    [Test]
    public void Move_WhenDirectionIsRight_HeadMovesOneCellRight()
    {
        // Arrange
        var snake = new Snake(new Dimensions(Height: 10, Width: 10));
        snake.Turn(Direction.Up);
        snake.Turn(Direction.Right);
        var headBefore = snake.Head;

        // Act
        snake.Move(false);

        // Assert
        Assert.That(snake.Head, Is.EqualTo(headBefore with { X = headBefore.X + 1 }));
    }
}
