using Microsoft.Xna.Framework;
using System;

namespace ParticleLife2D.DesktopGL.Simulation.Collections;

public interface IReadOnlyParticleTypeCollection
{
    public int Count { get; }

    public Color GetColor(int particleTypeId);
    public ReadOnlySpan<Color> GetColors();
}
