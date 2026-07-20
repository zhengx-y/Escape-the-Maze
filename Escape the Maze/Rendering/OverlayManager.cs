using System.Windows;
using System.Windows.Controls;

namespace Escape_the_Maze.Rendering
{
    public class OverlayManager
    {
        private readonly Image _entity;
        private readonly Image _wheelchairOverlay;

        public OverlayManager(Image entity, Image wheelchairOverlay = null)
        {
            _entity = entity;
            _wheelchairOverlay = wheelchairOverlay;
        }

        public void ShowEntity()
        {
            if (_entity != null)
                _entity.Visibility = Visibility.Visible;
        }

        public void HideEntity()
        {
            if (_entity != null)
                _entity.Visibility = Visibility.Collapsed;
        }

        public void ShowWheelchairHUD()
        {
            if (_wheelchairOverlay != null)
                _wheelchairOverlay.Visibility = Visibility.Visible;
        }

        public void HideWheelchairHUD()
        {
            if (_wheelchairOverlay != null)
                _wheelchairOverlay.Visibility = Visibility.Collapsed;
        }

        public void HideAll()
        {
            HideEntity();
            HideWheelchairHUD();
        }
    }
}