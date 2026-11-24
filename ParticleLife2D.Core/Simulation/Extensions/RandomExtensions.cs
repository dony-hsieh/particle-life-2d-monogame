using Microsoft.Xna.Framework;
using System;

namespace ParticleLife2D.Core.Simulation.Extensions;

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

        public Vector2 NextVector2(float xMin, float xMax, float yMin, float yMax)
        {
            if (xMin > xMax || yMin > yMax)
            {
                throw new ArgumentException("The min value cannot be greater than the max value.");
            }

            return new Vector2(
                (float)Random.Shared.NextDouble(xMin, xMax),
                (float)Random.Shared.NextDouble(yMin, yMax));
        }

        public double NextDouble(int minValue, int maxValue)
        {
            return random.NextDouble() * (maxValue - minValue) + minValue;
        }

        public double NextDouble(float minValue, float maxValue)
        {
            return random.NextDouble() * (maxValue - minValue) + minValue;
        }

        public double NextDouble(double minValue, double maxValue)
        {
            return random.NextDouble() * (maxValue - minValue) + minValue;
        }
    }
}
