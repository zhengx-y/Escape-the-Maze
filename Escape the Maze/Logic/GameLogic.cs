using System.Windows.Input;
using Escape_the_Maze.Models;
using Escape_the_Maze.Services;
using Escape_the_Maze.Rendering;

namespace Escape_the_Maze.Logic
{
    public class GameLogic
    {
        private readonly GridGenService _generator;
        private readonly MovementLogic _movement;
        private readonly ViewportRenderer _renderer;
        private readonly OverlayManager _overlayManager;

        public MazeResult Maze { get; private set; }
        public PlayerState Player { get; private set; }

        public GameLogic(ViewportRenderer renderer, OverlayManager overlayManager)
        {
            _generator = new GridGenService();
            _movement = new MovementLogic();
            _renderer = renderer;
            _overlayManager = overlayManager;

            StartNewGame();
        }

        public void StartNewGame()
        {
            Maze = _generator.GenerateMaze(21, 21);
            Player = new PlayerState(Maze.Start.x, Maze.Start.y);

            _overlayManager.HideAll();
            RenderFrame();
        }

        public bool MoveForward()
        {
            bool moved = _movement.TryMoveForward(Player, Maze.Grid);
            if (moved) RenderFrame();
            return IsAtExit();
        }

        public bool MoveBackward()
        {
            bool moved = _movement.TryMoveBackward(Player, Maze.Grid);
            if (moved) RenderFrame();
            return IsAtExit();
        }

        public bool TurnLeft()
        {
            _movement.TurnLeft(Player);
            RenderFrame();
            return IsAtExit();
        }

        public bool TurnRight()
        {
            _movement.TurnRight(Player);
            RenderFrame();
            return IsAtExit();
        }

        public void RenderFrame()
        {
            _renderer.Render(Player, Maze.Grid);
        }

        public bool IsAtExit()
        {
            return Player.X == Maze.Exit.x && Player.Y == Maze.Exit.y;
        }
    }
}