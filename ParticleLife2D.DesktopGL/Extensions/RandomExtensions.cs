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
    }
}
