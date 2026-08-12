using Microsoft.Xna.Framework;
using NumVector4 = System.Numerics.Vector4;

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

        public NumVector4 ToNormalizedRgbaVector()
        {
            return new NumVector4(
                color.R / 255.0f,
                color.G / 255.0f,
                color.B / 255.0f,
                color.A / 255.0f);
        }

        public static Color FromRgbaVector(NumVector4 v)
        {
            return new Color(
                (byte)MathHelper.Clamp((int)(v.X * 255.0f + 0.5f), 0, 255),
                (byte)MathHelper.Clamp((int)(v.Y * 255.0f + 0.5f), 0, 255),
                (byte)MathHelper.Clamp((int)(v.Z * 255.0f + 0.5f), 0, 255),
                (byte)MathHelper.Clamp((int)(v.W * 255.0f + 0.5f), 0, 255));
        }

        public static Color FromRgbaVector(in NumVector4 v)
        {
            return new Color(
                (byte)MathHelper.Clamp((int)(v.X * 255.0f + 0.5f), 0, 255),
                (byte)MathHelper.Clamp((int)(v.Y * 255.0f + 0.5f), 0, 255),
                (byte)MathHelper.Clamp((int)(v.Z * 255.0f + 0.5f), 0, 255),
                (byte)MathHelper.Clamp((int)(v.W * 255.0f + 0.5f), 0, 255));
        }
    }
}
