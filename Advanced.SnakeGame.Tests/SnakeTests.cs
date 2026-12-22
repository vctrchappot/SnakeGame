using Advanced.SnakeGame.Core;

namespace Advanced.SnakeGame.Tests;

public static class SnakeTests
{
    public class Move
    {
        [Fact]
        public void Move_WhenDirectionIsUp_HeadMovesOneCellUp()
        {
            // Arrange
            var snake = new Snake(new Dimensions(Height: 10, Width: 10));
            snake.Turn(Direction.Up);
            var headBefore = snake.Head;

            // Act
            snake.Move(grow: false);

            // Assert
            Assert.Equal(headBefore with { Y = headBefore.Y - 1 }, snake.Head);
        }
    
        [Fact]
        public void Move_WhenDirectionIsDown_HeadMovesOneCellDown()
        {
            // Arrange
            var snake = new Snake(new Dimensions(Height: 10, Width: 10));
            snake.Turn(Direction.Down);
            var headBefore = snake.Head;

            // Act
            snake.Move(grow: false);

            // Assert
            Assert.Equal(headBefore with { Y = headBefore.Y + 1 }, snake.Head);
        }
    
        [Fact]
        public void Move_WhenDirectionIsLeft_HeadMovesOneCellLeft()
        {
            // Arrange
            var snake = new Snake(new Dimensions(Height: 10, Width: 10));
            snake.Turn(Direction.Left);
            var headBefore = snake.Head;

            // Act
            snake.Move(grow: false);

            // Assert
            Assert.Equal(headBefore with { X = headBefore.X - 1 }, snake.Head);
        }
    
        [Fact]
        public void Move_WhenDirectionIsRight_HeadMovesOneCellRight()
        {
            // Arrange
            var snake = new Snake(new Dimensions(Height: 10, Width: 10));
            snake.Turn(Direction.Up);
            snake.Turn(Direction.Right);
            var headBefore = snake.Head;

            // Act
            snake.Move(grow: false);

            // Assert
            Assert.Equal(headBefore with { X = headBefore.X + 1 }, snake.Head);
        }
        
        [Fact]
        public void Move_WhenDirectionIsInvalid_HeadDoesNotMoveRight()
        {
            // Arrange
            var snake = new Snake(new Dimensions(Height: 10, Width: 10));
            snake.Turn(Direction.Right);
            var headBefore = snake.Head;

            // Act
            snake.Move(grow: false);

            // Assert
            Assert.Equal(headBefore with { X = headBefore.X - 1 }, snake.Head);
        }
    }

    public class Grow
    {
        [Fact]
        public void WhenPreyIsEaten_SnakeLenghtIncreases()
        {
            // Arrange
            var snake = new Snake(new Dimensions(Height: 10, Width: 10));
            var lengthBefore = snake.Length;

            // Act
            snake.Move(grow: true);

            // Assert
            Assert.Equal(lengthBefore + 1, snake.Length);
        }
    }
}