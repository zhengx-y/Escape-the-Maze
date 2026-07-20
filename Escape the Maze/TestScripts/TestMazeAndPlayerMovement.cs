using Escape_the_Maze.Logic;
using Escape_the_Maze.Models;
using Escape_the_Maze.Services;
using System;

namespace Escape_the_Maze.TestScripts
{
    internal class TestMazeAndPlayerMovement
    {
        public static void RunTest()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            GridGenService generator = new GridGenService();
            MovementLogic movement = new MovementLogic();

            int width = 21;
            int height = 21;

            MazeResult maze = generator.GenerateMaze(width, height);

            // Spawn player at start coordinates (random facing direction set automatically)
            PlayerState player = new PlayerState(maze.Start.x, maze.Start.y);

            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                DrawMaze(maze, player);

                // Display current stats & controls
                Console.WriteLine($"\n[Player Position] X: {player.X}, Y: {player.Y} | Facing: {player.Facing}");
                Console.WriteLine("[Controls] W: Step Forward | S: Step Backward | A: Turn Left | D: Turn Right | Q: Quit Test");

                // Check for win condition
                if (player.X == maze.Exit.x && player.Y == maze.Exit.y)
                {
                    Console.WriteLine("\n🎉 YOU ESCAPED THE MAZE! 🎉");
                    break;
                }

                while (Console.KeyAvailable)
                {
                    Console.ReadKey(intercept: true);
                }

                ConsoleKeyInfo key = Console.ReadKey(intercept: true);

                switch (key.Key)
                {
                    case ConsoleKey.W:
                        movement.TryMoveForward(player, maze.Grid);
                        break;
                    case ConsoleKey.S:
                        movement.TryMoveBackward(player, maze.Grid);
                        break;
                    case ConsoleKey.A:
                        movement.TurnLeft(player);
                        break;
                    case ConsoleKey.D:
                        movement.TurnRight(player);
                        break;
                    case ConsoleKey.Q:
                        isRunning = false;
                        break;
                }
            }
        }

        private static void DrawMaze(MazeResult maze, PlayerState player)
        {
            int width = maze.Grid.GetLength(0);
            int height = maze.Grid.GetLength(1);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    // 1. Draw Player FIRST at player position
                    if (x == player.X && y == player.Y)
                    {
                        string playerIcon = player.Facing switch
                        {
                            Direction.North => "▲ ",
                            Direction.East => "► ",
                            Direction.South => "▼ ",
                            Direction.West => "◄ ",
                            _ => "P "
                        };
                        Console.Write(playerIcon);
                    }
                    // 2. Exit Tile
                    else if (x == maze.Exit.x && y == maze.Exit.y)
                    {
                        Console.Write("E ");
                    }
                    // 3. Start Tile (visible once player steps away from (1,1))
                    else if (x == maze.Start.x && y == maze.Start.y)
                    {
                        Console.Write("S ");
                    }
                    // 4. Wall Textures
                    else if (maze.Grid[x, y] == 1) Console.Write("██");
                    else if (maze.Grid[x, y] == 2) Console.Write("▒▒");
                    else if (maze.Grid[x, y] == 3) Console.Write("░░");
                    // 5. Walkable Floor
                    else Console.Write("  ");
                }

                // FIX: Send cursor to next line after completing every row!
                Console.WriteLine();
            }

            Console.WriteLine("\n[Legend] ██: Normal Wall | ▒▒: Mid Zone | ░░: Exit Halo Zone");
        }
    }
}