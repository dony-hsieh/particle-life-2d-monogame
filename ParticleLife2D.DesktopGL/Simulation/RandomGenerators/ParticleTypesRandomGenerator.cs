using ParticleLife2D.DesktopGL.Extensions;
using ParticleLife2D.DesktopGL.Simulation.Collections;
using System;

namespace ParticleLife2D.DesktopGL.Simulation.RandomGenerators;

public class ParticleTypesRandomGenerator
{
    public ParticleTypeCollection CreateWithRandomColor(int number)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(number, 0);

        ParticleTypeCollection particleTypes = new();

        for (int i = 0; i < number; i++)
        {
            particleTypes.AddNewType(Random.Shared.NextColor());
        }

        return particleTypes;
    }

    public void RandomizeColors(ParticleTypeCollection particleTypes)
    {
        for (int i = 0; i < particleTypes.Count; i++)
        {
            particleTypes[i] = Random.Shared.NextColor();
        }
    }
}
