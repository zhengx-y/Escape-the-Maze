using Escape_the_Maze.Logic;
using Escape_the_Maze.Rendering;
using Escape_the_Maze.Services;
using System.Windows;
using System.Windows.Input;

namespace Escape_the_Maze
{
    public partial class MainWindow : Window
    {
        private readonly ViewportRenderer _renderer;
        private readonly OverlayManager _overlayManager;
        private readonly GameLogic _gameLogic;

        public MainWindow()
        {
            InitializeComponent();

            _renderer = new ViewportRenderer(320, 240);
            ViewportImage.Source = _renderer.Bitmap;

            _overlayManager = new OverlayManager(DoctorEntity);
            _gameLogic = new GameLogic(_renderer, _overlayManager);
        }

        private void BtnForward_Click(object sender, RoutedEventArgs e)
        {
            CheckExit(_gameLogic.MoveForward());
        }

        private void BtnBackward_Click(object sender, RoutedEventArgs e)
        {
            CheckExit(_gameLogic.MoveBackward());
        }

        private void BtnTurnLeft_Click(object sender, RoutedEventArgs e)
        {
            CheckExit(_gameLogic.TurnLeft());
        }

        private void BtnTurnRight_Click(object sender, RoutedEventArgs e)
        {
            CheckExit(_gameLogic.TurnRight());
        }

        private void CheckExit(bool reachedExit)
        {
            if (reachedExit)
            {
                MessageBox.Show("🎉 YOU ESCAPED THE MAZE! 🎉", "Victory");
                _gameLogic.StartNewGame();
            }
        }
    }
}