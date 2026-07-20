using System;

namespace Escape_the_Maze.Services
{
    public struct RaycastHit
    {
        public double Distance;
        public int Side;
        public int WallType;
    }

    public static class Raycaster
    {
        public static RaycastHit CastRay(double posX, double posY, double rayDirX, double rayDirY, int[,] grid)
        {
            int mapX = (int)Math.Floor(posX);
            int mapY = (int)Math.Floor(posY);

            double deltaDistX = Math.Abs(1.0 / (rayDirX == 0 ? 1e-10 : rayDirX));
            double deltaDistY = Math.Abs(1.0 / (rayDirY == 0 ? 1e-10 : rayDirY));

            int stepX = rayDirX < 0 ? -1 : 1;
            int stepY = rayDirY < 0 ? -1 : 1;

            double sideDistX = rayDirX < 0 ? (posX - mapX) * deltaDistX : (mapX + 1.0 - posX) * deltaDistX;
            double sideDistY = rayDirY < 0 ? (posY - mapY) * deltaDistY : (mapY + 1.0 - posY) * deltaDistY;

            int side = 0;
            int wallType = 1;

            while (mapX >= 0 && mapX < grid.GetLength(0) && mapY >= 0 && mapY < grid.GetLength(1))
            {
                if (sideDistX < sideDistY)
                {
                    sideDistX += deltaDistX;
                    mapX += stepX;
                    side = 0;
                }
                else
                {
                    sideDistY += deltaDistY;
                    mapY += stepY;
                    side = 1;
                }

                if (grid[mapX, mapY] > 0)
                {
                    wallType = grid[mapX, mapY];
                    break;
                }
            }

            double dist = (side == 0) ? (sideDistX - deltaDistX) : (sideDistY - deltaDistY);
            return new RaycastHit
            {
                Distance = Math.Max(0.05, dist),
                Side = side,
                WallType = wallType
            };
        }
    }
}