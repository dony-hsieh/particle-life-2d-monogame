using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Extensions;
using ParticleLife2D.DesktopGL.Simulation.Collections;
using ParticleLife2D.DesktopGL.Simulation.Types;
using System;
using System.Collections.Generic;

namespace ParticleLife2D.DesktopGL.Simulation;

public static class Randomizer
{
    public static ParticleTypeCollection CreateParticleTypeCollection(int number)
    {
        if (number <= 0)
        {
            throw new ArgumentException("The argument number cannot be less than 1.", nameof(number));
        }

        ParticleTypeCollection collection = new();

        for (int i = 0; i < number; i++)
        {
            collection.AddNewType(Random.Shared.NextColor());
        }

        return collection;
    }

    public static List<Particle> CreateParticles(int number,
                                                 ParticleTypeCollection particleTypeCollection,
                                                 int spaceWidth,
                                                 int spaceHeight)
    {
        if (number <= 0)
        {
            throw new ArgumentException("The argument number cannot be less than 1.", nameof(number));
        }
        if (particleTypeCollection.Count == 0)
        {
            throw new ArgumentException("The particleTypeCollection cannot be empty.", nameof(particleTypeCollection));
        }

        List<Particle> particles = new(number);

        for (int i = 0; i < number; i++)
        {
            particles.Add(new Particle(
                Random.Shared.Next(particleTypeCollection.Count),
                CreateVector(0, spaceWidth, 0, spaceHeight),
                Vector2.Zero));
        }

        return particles;
    }

    public static Vector2 CreateVector(float xMin, float xMax, float yMin, float yMax)
    {
        if (xMin > xMax || yMin > yMax)
        {
            throw new ArgumentException("The min value cannot be greater than the max value.");
        }

        return new Vector2(
            (float)Random.Shared.NextDouble(xMin, xMax),
            (float)Random.Shared.NextDouble(yMin, yMax));
    }

    public static void FillRuleTable(RuleTable<float> ruleTable, float minValue, float maxValue)
    {
        if (minValue > maxValue)
        {
            throw new ArgumentException("The min value cannot be greater than the max value.");
        }

        for (int row = 0; row < ruleTable.FieldCount; row++)
        {
            for (int col = 0; col < ruleTable.FieldCount; col++)
            {
                ruleTable[row, col] = (float)Random.Shared.NextDouble(minValue, maxValue);
            }
        }
    }
}
