using System;
using Escape_the_Maze.Services;

namespace Escape_the_Maze.TestScripts
{
    public static class TestGridGenService
    {
        public static void RunTest()
        {
            GridGenService generator = new GridGenService();
            int width = 21;
            int height = 21;

            MazeResult maze = generator.GenerateMaze(width, height);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    // Start & Exit positions
                    if (x == maze.Start.x && y == maze.Start.y)
                    {
                        Console.Write("S ");
                    }
                    else if (x == maze.Exit.x && y == maze.Exit.y)
                    {
                        Console.Write("E ");
                    }
                    // Wall Textures rendering
                    else if (maze.Grid[x, y] == 1)
                    {
                        Console.Write("██"); // Standard Wall (Far)
                    }
                    else if (maze.Grid[x, y] == 2)
                    {
                        Console.Write("▒▒"); // Medium Altered Wall
                    }
                    else if (maze.Grid[x, y] == 3)
                    {
                        Console.Write("░░"); // Heavily Altered Wall (Near Exit)
                    }
                    else
                    {
                        Console.Write("  "); // Walkable Floor (0)
                    }
                }
                Console.WriteLine();
            }

            Console.WriteLine("\n[Legend] ██: Normal Wall | ▒▒: Mid Zone | ░░: Exit Halo Zone");
        }
    }
}