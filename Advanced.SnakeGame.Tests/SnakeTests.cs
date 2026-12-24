using Advanced.SnakeGame.Core.Enums;
using Advanced.SnakeGame.Core.Models;

namespace Advanced.SnakeGame.Tests;

public static class SnakeTests
{
    public class Move
    {
        [Fact]
        public void MovesOneCellUp_WhenDirectionIsUp()
        {
            // Arrange
            var snake = new Snake(Direction.Left, [new Position(5, 5)]);
            snake.TryTurn(Direction.Up);
            var headBefore = snake.Head;

            // Act
            snake.Move();

            // Assert
            Assert.Equal(headBefore with { Y = headBefore.Y - 1 }, snake.Head);
        }
    
        [Fact]
        public void MovesOneCellDown_WhenDirectionIsDown()
        {
            // Arrange
            var snake = new Snake(Direction.Left, [new Position(5, 5)]);
            snake.TryTurn(Direction.Down);
            var headBefore = snake.Head;

            // Act
            snake.Move();

            // Assert
            Assert.Equal(headBefore with { Y = headBefore.Y + 1 }, snake.Head);
        }
    
        [Fact]
        public void MovesOneCellLeft_WhenDirectionIsLeft()
        {
            // Arrange
            var snake = new Snake(Direction.Left, [new Position(5, 5)]);
            var headBefore = snake.Head;

            // Act
            snake.Move();

            // Assert
            Assert.Equal(headBefore with { X = headBefore.X - 1 }, snake.Head);
        }
    
        [Fact]
        public void MovesOneCellRight_WhenDirectionIsRight()
        {
            // Arrange
            var snake = new Snake(Direction.Left, [new Position(5, 5)]);
            snake.TryTurn(Direction.Up);
            snake.TryTurn(Direction.Right);
            var headBefore = snake.Head;

            // Act
            snake.Move();

            // Assert
            Assert.Equal(headBefore with { X = headBefore.X + 1 }, snake.Head);
        }
    }

    public class Turn
    {
        [Fact]
        public void DoesNotTurnRight_WhenDirectionIsInvalid()
        {
            // Arrange
            var snake = new Snake(Direction.Left, [new Position(5, 5)]);

            // Act
            var hasTurned = snake.TryTurn(Direction.Right);

            // Assert
            Assert.False(hasTurned);
        }
        
        [Fact]
        public void DoesNotTurnLeft_WhenDirectionIsInvalid()
        {
            // Arrange
            var snake = new Snake(Direction.Right, [new Position(5, 5)]);

            // Act
            var hasTurned = snake.TryTurn(Direction.Left);

            // Assert
            Assert.False(hasTurned);
        }
        
        [Fact]
        public void DoesNotTurnUp_WhenDirectionIsInvalid()
        {
            // Arrange
            var snake = new Snake(Direction.Down, [new Position(5, 5)]);

            // Act
            var hasTurned = snake.TryTurn(Direction.Up);

            // Assert
            Assert.False(hasTurned);
        }
        
        [Fact]
        public void DoesNotTurnDown_WhenDirectionIsInvalid()
        {
            // Arrange
            var snake = new Snake(Direction.Up, [new Position(5, 5)]);

            // Act
            var hasTurned = snake.TryTurn(Direction.Down);

            // Assert
            Assert.False(hasTurned);
        }
    }

    public class Grow
    {
        [Fact]
        public void SnakeLengthIncreases_WhenPreyIsEaten()
        {
            // Arrange
            var snake = new Snake(Direction.Left, [new Position(5, 5)]);
            var lengthBefore = snake.Length;

            // Act
            snake.Grow();
            snake.Move();

            // Assert
            Assert.Equal(lengthBefore + 1, snake.Length);
        }
    }

    public class CheckSelfCollision
    {
        [Fact]
        public void ReturnsTrue_WhenSnakeCollidesWithSelf()
        {
            // Arrange
            var snake = new Snake(Direction.Left, [new Position(5, 5), new Position(5, 5),]);

            // Act
            var hasCollided = snake.CheckSelfCollision();

            // Assert
            Assert.True(hasCollided);
        }
        
        [Fact]
        public void ReturnsFalse_WhenSnakeDoesNotCollidesWithSelf()
        {
            // Arrange
            var snake = new Snake(Direction.Left, [new Position(5, 5), new Position(5, 4),]);

            // Act
            var hasCollided = snake.CheckSelfCollision();

            // Assert
            Assert.False(hasCollided);
        }
    }
}