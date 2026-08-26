using Microsoft.Xna.Framework;

namespace ParticleLife2D.DesktopGL.Application.Gui;

public class ColorScaleMappingFactory
{
    public ColorScaleMapping Create(Color[] colorStopArray, int scaleNumber)
    {
        return new ColorScaleMapping(colorStopArray, scaleNumber);
    }
}
