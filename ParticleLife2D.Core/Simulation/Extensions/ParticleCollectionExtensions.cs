using Microsoft.Xna.Framework;
using ParticleLife2D.Core.Simulation.Types;
using System;
using System.Collections.Generic;

namespace ParticleLife2D.Core.Simulation.Extensions;

public static class ParticleCollectionExtensions
{
    extension(List<Particle>)
    {
        public static List<Particle> CreateRandomParticles(int number,
                                                           int particleTypesNumber,
                                                           int spaceWidth,
                                                           int spaceHeight)
        {
            if (number <= 0 || particleTypesNumber <= 0)
            {
                return [];
            }

            List<Particle> particles = new(number);

            for (int i = 0; i < number; i++)
            {
                particles.Add(new Particle(
                    Random.Shared.Next(particleTypesNumber),
                    Random.Shared.NextVector2(0, spaceWidth, 0, spaceHeight),
                    Vector2.Zero));
            }

            return particles;
        }
    }

    extension(List<Particle> particles)
    {
        public void RandomizeParticles(int particleTypesNumber, int spaceWidth, int spaceHeight)
        {
            foreach (Particle p in particles)
            {
                p.TypeId = Random.Shared.Next(particleTypesNumber);
                p.Position = Random.Shared.NextVector2(0, spaceWidth, 0, spaceHeight);
                p.Velocity = Vector2.Zero;
                p.LocalDensity = 0.0f;
            }
        }

        public void ReassignParticleTypeIds(int particleTypesNumber)
        {
            foreach (Particle p in particles)
            {
                p.TypeId = Random.Shared.Next(particleTypesNumber);
            }
        }
    }
}
