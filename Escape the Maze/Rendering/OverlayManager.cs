using System.Windows;
using System.Windows.Controls;

namespace Escape_the_Maze.Rendering
{
    public class OverlayManager
    {
        private readonly Image _doctorEntity;
        private readonly Image _wheelchairOverlay;

        public OverlayManager(Image doctorEntity, Image wheelchairOverlay = null)
        {
            _doctorEntity = doctorEntity;
            _wheelchairOverlay = wheelchairOverlay;
        }

        public void ShowDoctorEntity()
        {
            if (_doctorEntity != null)
                _doctorEntity.Visibility = Visibility.Visible;
        }

        public void HideDoctorEntity()
        {
            if (_doctorEntity != null)
                _doctorEntity.Visibility = Visibility.Collapsed;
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
            HideDoctorEntity();
            HideWheelchairHUD();
        }
    }
}