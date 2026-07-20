using Escape_the_Maze.Models;

namespace Escape_the_Maze.Logic
{
    public class MovementLogic
    {
        public void TurnLeft(PlayerState player)
        {
            player.Facing = player.Facing switch
            {
                Direction.North => Direction.West,
                Direction.West => Direction.South,
                Direction.South => Direction.East,
                Direction.East => Direction.North,
                _ => player.Facing
            };
        }

        public void TurnRight(PlayerState player)
        {
            player.Facing = player.Facing switch
            {
                Direction.North => Direction.East,
                Direction.East => Direction.South,
                Direction.South => Direction.West,
                Direction.West => Direction.North,
                _ => player.Facing
            };
        }

        public bool TryMoveForward(PlayerState player, int[,] grid)
        {
            var (targetX, targetY) = GetNextCoordinates(player.X, player.Y, player.Facing);

            if (CanMoveTo(targetX, targetY, grid))
            {
                player.X = targetX;
                player.Y = targetY;
                return true;
            }

            return false;
        }

        public bool TryMoveBackward(PlayerState player, int[,] grid)
        {
            Direction opposite = player.Facing switch
            {
                Direction.North => Direction.South,
                Direction.South => Direction.North,
                Direction.East => Direction.West,
                Direction.West => Direction.East,
                _ => player.Facing
            };

            var (targetX, targetY) = GetNextCoordinates(player.X, player.Y, opposite);

            if (CanMoveTo(targetX, targetY, grid))
            {
                player.X = targetX;
                player.Y = targetY;
                return true;
            }

            return false;
        }

        private (int x, int y) GetNextCoordinates(int currentX, int currentY, Direction dir)
        {
            return dir switch
            {
                Direction.North => (currentX, currentY - 1),
                Direction.South => (currentX, currentY + 1),
                Direction.East => (currentX + 1, currentY),
                Direction.West => (currentX - 1, currentY),
                _ => (currentX, currentY)
            };
        }

        private bool CanMoveTo(int x, int y, int[,] grid)
        {
            int width = grid.GetLength(0);
            int height = grid.GetLength(1);

            // Bounds check
            if (x < 0 || x >= width || y < 0 || y >= height)
                return false;

            int tile = grid[x, y];

            // Walkable tiles: Floor (0), Start Tile (5), Exit Door (9)
            return tile == 0 || tile == 5 || tile == 9;
        }
    }
}