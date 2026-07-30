using Microsoft.Xna.Framework;

namespace ParticleLife2D.DesktopGL.Extensions;

public static class MonoGameColorExtensions
{
    extension (Color color)
    {
        public uint ToAbgrUint()
        {
            return ((uint)color.A << 24) |
                   ((uint)color.B << 16) |
                   ((uint)color.G <<  8) |
                    (uint)color.R;
        }
    }
}
