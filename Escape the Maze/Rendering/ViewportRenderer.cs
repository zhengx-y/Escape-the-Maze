using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Escape_the_Maze.Models;

namespace Escape_the_Maze.Services
{
    public class ViewportRenderer
    {
        private readonly int _screenWidth;
        private readonly int _screenHeight;
        private readonly WriteableBitmap _bitmap;
        private readonly byte[] _pixelBuffer;
        private readonly LightingEngine _lighting = new LightingEngine();

        private const double WALL_SCALE = 1.0;
        private const double EYE_LEVEL = 0.50;

        public WriteableBitmap Bitmap => _bitmap;

        public ViewportRenderer(int width = 320, int height = 240)
        {
            _screenWidth = width;
            _screenHeight = height;
            _bitmap = new WriteableBitmap(_screenWidth, _screenHeight, 96, 96, PixelFormats.Bgra32, null);
            _pixelBuffer = new byte[_screenWidth * _screenHeight * 4];
        }

        public void Render(PlayerState player, int[,] grid)
        {
            Array.Clear(_pixelBuffer, 0, _pixelBuffer.Length);

            GetVectorAndPlane(player.Facing, out double dirX, out double dirY, out double planeX, out double planeY);

            double posX = player.X + 0.5;
            double posY = player.Y + 0.5;
            int horizonY = (int)(_screenHeight * EYE_LEVEL);

            for (int x = 0; x < _screenWidth; x++)
            {
                double cameraX = 2.0 * x / (double)_screenWidth - 1.0;
                double rayDirX = dirX + planeX * cameraX;
                double rayDirY = dirY + planeY * cameraX;

                double coneFactor = _lighting.CalculateFlashlightCone(cameraX);

                // 1. Raycast
                var hit = Raycaster.CastRay(posX, posY, rayDirX, rayDirY, grid);

                int sliceHeight = (int)((_screenHeight * WALL_SCALE) / hit.Distance);
                int drawStart = Math.Max(0, horizonY - (sliceHeight / 2));
                int drawEnd = Math.Min(_screenHeight - 1, horizonY + (sliceHeight / 2));

                // Calculate horizontal wall texture offset (0.0 to 1.0)
                double wallX;
                if (hit.Side == 0)
                    wallX = posY + hit.Distance * rayDirY;
                else
                    wallX = posX + hit.Distance * rayDirX;
                wallX -= Math.Floor(wallX);

                // 2. Ceiling
                for (int y = 0; y < drawStart; y++)
                {
                    double rowDist = (WALL_SCALE * 0.5 * _screenHeight) / (horizonY - y);
                    int tileX = (int)Math.Floor(posX + rowDist * rayDirX);
                    int tileY = (int)Math.Floor(posY + rowDist * rayDirY);

                    double light = _lighting.CalculateLight(rowDist, coneFactor);
                    byte baseColor = (byte)((tileX + tileY) % 2 == 0 ? 18 : 8);
                    byte c = (byte)(baseColor * light);

                    SetPixel(x, y, c, c, c);
                }

                // 3. Floor
                for (int y = drawEnd + 1; y < _screenHeight; y++)
                {
                    double rowDist = (WALL_SCALE * 0.5 * _screenHeight) / (y - horizonY);
                    int tileX = (int)Math.Floor(posX + rowDist * rayDirX);
                    int tileY = (int)Math.Floor(posY + rowDist * rayDirY);

                    double light = _lighting.CalculateLight(rowDist, coneFactor);
                    byte baseColor = (byte)((tileX + tileY) % 2 == 0 ? 25 : 12);
                    byte c = (byte)(baseColor * light);

                    SetPixel(x, y, c, c, c);
                }

                // 4. Wall (with Procedural Texture)
                double wallLight = _lighting.CalculateLight(hit.Distance, coneFactor);

                for (int y = drawStart; y <= drawEnd; y++)
                {
                    // Map screen Y to a 0..64 texture vertical index
                    int textureY = (int)(((y - drawStart) / (double)(drawEnd - drawStart)) * 64.0);

                    var (r, g, b) = _lighting.GetWallColor(hit.WallType, hit.Side, wallLight, wallX, textureY);
                    SetPixel(x, y, r, g, b);
                }
            }

            _bitmap.WritePixels(new System.Windows.Int32Rect(0, 0, _screenWidth, _screenHeight), _pixelBuffer, _screenWidth * 4, 0);
        }

        private void GetVectorAndPlane(Direction facing, out double dirX, out double dirY, out double planeX, out double planeY)
        {
            double fovFactor = 2.7;

            switch (facing)
            {
                case Direction.East: dirX = 1; dirY = 0; planeX = 0; planeY = fovFactor; break;
                case Direction.South: dirX = 0; dirY = 1; planeX = -fovFactor; planeY = 0; break;
                case Direction.West: dirX = -1; dirY = 0; planeX = 0; planeY = -fovFactor; break;
                case Direction.North: default: dirX = 0; dirY = -1; planeX = fovFactor; planeY = 0; break;
            }
        }

        private void SetPixel(int x, int y, byte r, byte g, byte b)
        {
            int i = (y * _screenWidth + x) * 4;
            _pixelBuffer[i] = b;
            _pixelBuffer[i + 1] = g;
            _pixelBuffer[i + 2] = r;
            _pixelBuffer[i + 3] = 255;
        }
    }
}