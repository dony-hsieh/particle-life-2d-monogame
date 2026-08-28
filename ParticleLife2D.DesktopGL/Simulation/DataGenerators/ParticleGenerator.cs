using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Extensions;
using ParticleLife2D.DesktopGL.Simulation.Collections;
using ParticleLife2D.DesktopGL.Simulation.Types;
using System;
using System.Collections.Generic;

namespace ParticleLife2D.DesktopGL.Simulation.DataGenerators;

public class ParticleGenerator
{
    public List<Particle> CreateRandomParticles(ParticleTypeCollection particleTypes,
                                                int number,
                                                int spaceWidth,
                                                int spaceHeight)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(number, 0);
        if (particleTypes.Count == 0)
        {
            throw new ArgumentException("The particleTypes collection cannot be empty.", nameof(particleTypes));
        }

        List<Particle> particles = new(number);

        for (int i = 0; i < number; i++)
        {
            particles.Add(new Particle(
                Random.Shared.Next(particleTypes.Count),
                Random.Shared.NextVector2(0, spaceWidth, 0, spaceHeight),
                Vector2.Zero));
        }

        return particles;
    }

    public void RandomizeParticles(ParticleTypeCollection particleTypes,
                                   IReadOnlyList<Particle> particles,
                                   int spaceWidth,
                                   int spaceHeight)
    {
        foreach (Particle p in particles)
        {
            p.TypeId = Random.Shared.Next(particleTypes.Count);
            p.Position = Random.Shared.NextVector2(0, spaceWidth, 0, spaceHeight);
            p.Velocity = Vector2.Zero;
            p.LocalDensity = 0.0f;
        }
    }

    public void ReassignParticleTypeIds(IReadOnlyList<Particle> particles, ParticleTypeCollection particleTypes)
    {
        foreach (Particle p in particles)
        {
            p.TypeId = Random.Shared.Next(particleTypes.Count);
        }
    }
}
