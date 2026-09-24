using ParticleLife2D.Core.Extensions;
using ParticleLife2D.Core.Simulation.Collections;
using System;

namespace ParticleLife2D.Core.Simulation.DataGenerators;

public class ParticleTypeGenerator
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
