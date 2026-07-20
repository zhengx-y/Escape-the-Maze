using System;
using System.Collections.Generic;

namespace Escape_the_Maze.Services
{
    public class MazeResult
    {
        public int[,] Grid { get; set; }
        public (int x, int y) Start { get; set; }
        public (int x, int y) Exit { get; set; }
    }

    internal class GridGenService
    {
        private readonly Random _random = new Random();

        /// <summary>
        /// Generates a maze with wider connectivity, shorter straight hallways, and custom dimensions.
        /// </summary>
        /// <param name="width">Width of grid (Will auto-round up to next odd number)</param>
        /// <param name="height">Height of grid (Will auto-round up to next odd number)</param>
        /// <param name="loopChance">Higher values (0.25 - 0.35) create frequent alternate pathways/loops.</param>
        /// <param name="maxStraightSteps">Lower values (0 or 1) limit hallway lengths and force constant turns.</param>
        public MazeResult GenerateMaze(int width = 35, int height = 35, double loopChance = 0.28, int maxStraightSteps = 1)
        {
            if (width % 2 == 0) width++;
            if (height % 2 == 0) height++;

            int[,] grid = new int[width, height];

            // Initialize entire grid as solid walls
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                    grid[x, y] = 1;

            Stack<(int x, int y, int dirX, int dirY, int steps)> stack = new Stack<(int, int, int, int, int)>();
            Dictionary<(int x, int y), int> distances = new Dictionary<(int x, int y), int>();

            (int x, int y) start = (1, 1);
            grid[start.x, start.y] = 0;
            stack.Push((start.x, start.y, 0, 0, 0));
            distances[start] = 0;

            int bottomRowY = height - 2;
            (int x, int y) farthestBottomTile = (1, bottomRowY);
            int maxBottomDistance = -1;

            // 1. Core Maze Generation (Depth-First Search)
            while (stack.Count > 0)
            {
                var current = stack.Peek();
                var neighbors = GetUnvisitedNeighbors(
                    grid,
                    current.x,
                    current.y,
                    width,
                    height,
                    current.dirX,
                    current.dirY,
                    current.steps,
                    maxStraightSteps
                );

                if (neighbors.Count > 0)
                {
                    var next = neighbors[_random.Next(neighbors.Count)];

                    int dx = next.x - current.x;
                    int dy = next.y - current.y;

                    int wallX = current.x + dx / 2;
                    int wallY = current.y + dy / 2;
                    grid[wallX, wallY] = 0;
                    grid[next.x, next.y] = 0;

                    int newDist = distances[(current.x, current.y)] + 2;
                    distances[(next.x, next.y)] = newDist;

                    if (next.y == bottomRowY && newDist > maxBottomDistance)
                    {
                        maxBottomDistance = newDist;
                        farthestBottomTile = (next.x, next.y);
                    }

                    int unitDx = dx / 2;
                    int unitDy = dy / 2;
                    int newSteps = (unitDx == current.dirX && unitDy == current.dirY) ? current.steps + 1 : 1;

                    stack.Push((next.x, next.y, unitDx, unitDy, newSteps));
                }
                else
                {
                    stack.Pop();
                }
            }

            // 2. Punch alternate routes to remove long dead-ends & make interconnected paths
            BraidMaze(grid, width, height, loopChance);

            // Ensure exit point is open floor
            grid[farthestBottomTile.x, farthestBottomTile.y] = 0;

            // Apply texture zones relative to exit
            ApplyRadialWallTextures(grid, width, height, farthestBottomTile);

            // Keep start and exit tiles clean floor (0)
            grid[start.x, start.y] = 0;
            grid[farthestBottomTile.x, farthestBottomTile.y] = 0;

            return new MazeResult
            {
                Grid = grid,
                Start = start,
                Exit = farthestBottomTile
            };
        }

        private List<(int x, int y)> GetUnvisitedNeighbors(
            int[,] grid,
            int x,
            int y,
            int width,
            int height,
            int lastDirX,
            int lastDirY,
            int steps,
            int maxSteps)
        {
            List<(int x, int y)> neighbors = new List<(int x, int y)>();
            (int dx, int dy)[] directions = { (0, -2), (0, 2), (2, 0), (-2, 0) };

            foreach (var (dx, dy) in directions)
            {
                int nx = x + dx;
                int ny = y + dy;

                if (nx > 0 && nx < width - 1 && ny > 0 && ny < height - 1)
                {
                    if (grid[nx, ny] == 1)
                    {
                        int unitDx = dx / 2;
                        int unitDy = dy / 2;

                        // Restrict straight runs if steps limit reached
                        if (steps >= maxSteps && unitDx == lastDirX && unitDy == lastDirY)
                        {
                            continue;
                        }

                        neighbors.Add((nx, ny));
                    }
                }
            }

            // Fallback: If restricting straight steps left no valid options, allow a straight step to prevent premature dead-ends
            if (neighbors.Count == 0 && maxSteps > 0)
            {
                foreach (var (dx, dy) in directions)
                {
                    int nx = x + dx;
                    int ny = y + dy;

                    if (nx > 0 && nx < width - 1 && ny > 0 && ny < height - 1)
                    {
                        if (grid[nx, ny] == 1)
                        {
                            neighbors.Add((nx, ny));
                        }
                    }
                }
            }

            return neighbors;
        }

        private void ApplyRadialWallTextures(int[,] grid, int width, int height, (int x, int y) exit)
        {
            double innerRadius = 4.0;
            double outerRadius = 18.0;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (grid[x, y] != 0)
                    {
                        double distance = Math.Sqrt(Math.Pow(x - exit.x, 2) + Math.Pow(y - exit.y, 2));

                        if (distance <= innerRadius)
                        {
                            grid[x, y] = 3; // Zone 3 (Near Exit)
                        }
                        else if (distance <= outerRadius)
                        {
                            grid[x, y] = 2; // Zone 2 (Midway)
                        }
                        else
                        {
                            grid[x, y] = 1; // Zone 1 (Far Outer)
                        }
                    }
                }
            }
        }

        private void BraidMaze(int[,] grid, int width, int height, double chance)
        {
            for (int x = 2; x < width - 2; x++)
            {
                for (int y = 2; y < height - 2; y++)
                {
                    if (grid[x, y] == 1 && _random.NextDouble() < chance)
                    {
                        // Safely knock down a wall to create loops without creating open 2x2 voids or floating 1x1 pillars
                        if (!WouldCreate2x2Room(grid, x, y) && !WouldCreateIsolatedPillar(grid, x, y))
                        {
                            grid[x, y] = 0;
                        }
                    }
                }
            }
        }

        private bool WouldCreate2x2Room(int[,] grid, int x, int y)
        {
            grid[x, y] = 0;

            bool quadTL = (grid[x - 1, y - 1] == 0 && grid[x, y - 1] == 0 && grid[x - 1, y] == 0);
            bool quadTR = (grid[x, y - 1] == 0 && grid[x + 1, y - 1] == 0 && grid[x + 1, y] == 0);
            bool quadBL = (grid[x - 1, y] == 0 && grid[x - 1, y + 1] == 0 && grid[x, y + 1] == 0);
            bool quadBR = (grid[x + 1, y] == 0 && grid[x, y + 1] == 0 && grid[x + 1, y + 1] == 0);

            grid[x, y] = 1;

            return quadTL || quadTR || quadBL || quadBR;
        }

        private bool WouldCreateIsolatedPillar(int[,] grid, int x, int y)
        {
            grid[x, y] = 0;

            (int dx, int dy)[] checks = { (0, -1), (0, 1), (-1, 0), (1, 0) };
            bool createsPillar = false;

            foreach (var (dx, dy) in checks)
            {
                int wx = x + dx;
                int wy = y + dy;

                if (grid[wx, wy] != 0)
                {
                    if (grid[wx, wy - 1] == 0 &&
                        grid[wx, wy + 1] == 0 &&
                        grid[wx - 1, wy] == 0 &&
                        grid[wx + 1, wy] == 0)
                    {
                        createsPillar = true;
                        break;
                    }
                }
            }

            grid[x, y] = 1;

            return createsPillar;
        }
    }
}