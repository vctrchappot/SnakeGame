using Advanced.SnakeGame.Core;

namespace Advanced.SnakeGame.Tests;

public static class SnakeTests
{
    public class Move
    {
        [Fact]
        public void WhenDirectionIsUp_HeadMovesOneCellUp()
        {
            // Arrange
            var snake = Default.GetDefaultSnake(null);
            snake.Turn(Direction.Up);
            var headBefore = snake.Head;

            // Act
            snake.Move(grow: false);

            // Assert
            Assert.Equal(headBefore with { Y = headBefore.Y - 1 }, snake.Head);
        }
    
        [Fact]
        public void WhenDirectionIsDown_HeadMovesOneCellDown()
        {
            // Arrange
            var snake = Default.GetDefaultSnake(null);
            snake.Turn(Direction.Down);
            var headBefore = snake.Head;

            // Act
            snake.Move(grow: false);

            // Assert
            Assert.Equal(headBefore with { Y = headBefore.Y + 1 }, snake.Head);
        }
    
        [Fact]
        public void WhenDirectionIsLeft_HeadMovesOneCellLeft()
        {
            // Arrange
            var snake = Default.GetDefaultSnake(null);
            snake.Turn(Direction.Left);
            var headBefore = snake.Head;

            // Act
            snake.Move(grow: false);

            // Assert
            Assert.Equal(headBefore with { X = headBefore.X - 1 }, snake.Head);
        }
    
        [Fact]
        public void WhenDirectionIsRight_HeadMovesOneCellRight()
        {
            // Arrange
            var snake = Default.GetDefaultSnake(null);
            snake.Turn(Direction.Up);
            snake.Turn(Direction.Right);
            var headBefore = snake.Head;

            // Act
            snake.Move(grow: false);

            // Assert
            Assert.Equal(headBefore with { X = headBefore.X + 1 }, snake.Head);
        }
        
        [Fact]
        public void WhenDirectionIsInvalid_HeadDoesNotMoveRight()
        {
            // Arrange
            var snake = Default.GetDefaultSnake(null);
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
            var snake = Default.GetDefaultSnake(null);
            var lengthBefore = snake.Length;

            // Act
            snake.Move(grow: true);

            // Assert
            Assert.Equal(lengthBefore + 1, snake.Length);
        }
    }

    public class Collision
    {
        [Fact]
        public void WhenPositionHitsBorder_ReturnsTrue()
        {
            // Arrange
            var board = new Board(new Dimensions(Height: 1, Width: 1));
            var position = new Position(0, 0);

            // Act
            var hasCollided = board.CheckBorderCollision(position);

            // Assert
            Assert.True(hasCollided);
        }
        
        [Fact]
        public void WhenSnakeCollidesWithSelf_ReturnsTrue()
        {
            // Arrange
            var snake = Default.GetDefaultSnake(new Position(5, 5));

            // Act
            var hasCollided = snake.CheckSelfCollision();

            // Assert
            Assert.True(hasCollided);
        }
    }

    private class Default
    {
        public static Snake GetDefaultSnake(Position? headPos)
        {
            return new Snake(
                new Dimensions(10, 10),
                headPos ?? new Position(5, 5 - 1),
                new Position(5, 5),
                new Position(5, 5 + 1)
            );
        }
    }
}