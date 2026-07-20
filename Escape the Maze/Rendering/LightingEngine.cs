using System;

namespace Escape_the_Maze.Services
{
    public class LightingEngine
    {
        public double MaxVisibility { get; set; } = 5.5;
        public double BeamWidth { get; set; } = 0.65;

        public double CalculateFlashlightCone(double cameraX)
        {
            double normX = Math.Min(1.0, Math.Abs(cameraX) / BeamWidth);
            // Smooth flashlight falloff
            return 1.0 - (normX * normX * (3.0 - 2.0 * normX));
        }

        public double CalculateLight(double distance, double coneFactor)
        {
            double distFalloff = 1.0 - Math.Pow(distance / MaxVisibility, 1.8);
            distFalloff = Math.Max(0.0, Math.Min(1.0, distFalloff));

            double beamLight = distFalloff * coneFactor;

            // Keeps dark corners slightly readable for navigation
            double ambient = 0.08 * distFalloff;

            return Math.Max(ambient, beamLight);
        }

        public (byte r, byte g, byte b) GetWallColor(int wallType, int side, double light, double wallX, int textureY)
        {
            // 1. Base Zone Colors
            byte baseR, baseG, baseB;
            switch (wallType)
            {
                case 1: baseR = 65; baseG = 68; baseB = 75; break;  // Dark Grey
                case 2: baseR = 30; baseG = 30; baseB = 35; break;  // Near Black
                case 3: baseR = 110; baseG = 18; baseB = 18; break; // Very Dark Red
                default: baseR = 40; baseG = 40; baseB = 40; break;
            }

            // 2. Procedural Noise & Brick Pattern
            int texX = (int)(wallX * 64.0) % 64;
            int texY = textureY % 64;

            // Fast pseudo-random hash for pixel noise
            int noise = ((texX * 37 + texY * 17) ^ (texX * texY)) % 25 - 12;

            // Simple mortar/grout line cutout
            bool isMortar = (texY % 8 == 0) || ((texY / 8) % 2 == 0 ? texX % 16 == 0 : (texX + 8) % 16 == 0);
            if (isMortar) noise -= 20;

            // Clamp output RGB
            int r = Math.Clamp(baseR + noise, 0, 255);
            int g = Math.Clamp(baseG + noise, 0, 255);
            int b = Math.Clamp(baseB + noise, 0, 255);

            // 3. Side Shading (50% reduction for strong corner contrast)
            if (side == 1)
            {
                r = (int)(r * 0.50);
                g = (int)(g * 0.50);
                b = (int)(b * 0.50);
            }

            return ((byte)(r * light), (byte)(g * light), (byte)(b * light));
        }
    }
}