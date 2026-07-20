using System;

namespace Escape_the_Maze.Models
{
    public class PlayerState
    {
        public int X { get; set; }
        public int Y { get; set; }
        public Direction Facing { get; set; }

        public PlayerState(int startX, int startY)
        {
            X = startX;
            Y = startY;

            // Randomly pick initial facing direction (North, East, South, West)
            Array directions = Enum.GetValues(typeof(Direction));
            Facing = (Direction)directions.GetValue(new Random().Next(directions.Length));
        }
    }
}