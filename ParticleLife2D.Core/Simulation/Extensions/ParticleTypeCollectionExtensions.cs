using ParticleLife2D.Core.Simulation.Collections;
using System;

namespace ParticleLife2D.Core.Simulation.Extensions;

public static class ParticleTypeCollectionExtensions
{
    extension(ParticleTypeCollection)
    {
        public static ParticleTypeCollection CreateWithRandomColor(int number)
        {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(number, 0);

            ParticleTypeCollection particleTypes = new();

            for (int i = 0; i < number; i++)
            {
                particleTypes.AddNewType(Random.Shared.NextColor());
            }

            return particleTypes;
        }
    }

    extension(ParticleTypeCollection particleTypes)
    {
        public void RandomizeColors()
        {
            for (int i = 0; i < particleTypes.Count; i++)
            {
                particleTypes[i] = Random.Shared.NextColor();
            }
        }
    }
}
