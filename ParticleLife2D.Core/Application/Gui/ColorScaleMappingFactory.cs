using Microsoft.Xna.Framework;

namespace ParticleLife2D.Core.Application.Gui;

public class ColorScaleMappingFactory
{
    public ColorScaleMapping Create(Color[] colorStopArray, int scaleNumber)
    {
        return new ColorScaleMapping(colorStopArray, scaleNumber);
    }
}
