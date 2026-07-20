using Microsoft.Xna.Framework;
using System;

namespace ParticleLife2D.DesktopGL.Extensions;

public static class RandomExtensions
{
    extension(Random random)
    {
        public Color NextColor()
        {
            return new Color(random.Next(256), random.Next(256), random.Next(256));
        }

        public Color NextColorAlpha()
        {
            return new Color(random.Next(256), random.Next(256), random.Next(256), random.Next(256));
        }

        public double NextDouble(int minValue, int maxValue)
        {
            return random.NextDouble() * (maxValue - minValue) + minValue;
        }

        public double NextDouble(float minValue, float maxValue)
        {
            return random.NextDouble() * (maxValue - minValue) + minValue;
        }
    }
}
