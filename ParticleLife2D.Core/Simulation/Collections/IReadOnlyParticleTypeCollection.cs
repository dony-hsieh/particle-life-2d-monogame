using Microsoft.Xna.Framework;

namespace ParticleLife2D.Core.Simulation.Collections;

public interface IReadOnlyParticleTypeCollection
{
    public int Count { get; }

    public Color this[int particleTypeId] { get; }

    public Color[] GetColorArray();
}
