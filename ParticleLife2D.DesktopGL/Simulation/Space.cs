using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Extensions;
using ParticleLife2D.DesktopGL.Simulation.Collections;
using ParticleLife2D.DesktopGL.Simulation.Types;
using System;
using System.Collections.Generic;

namespace ParticleLife2D.DesktopGL.Simulation;

public class Space
{
    private Random _random;

    // Space size
    private int _width;
    private int _height;

    // Particle collections
    private ParticleTypeCollection _particleTypeCollection;
    private List<Particle> _particles;

    // Space partition
    private SpatialHashmap _spatialHashmap;

    // Rule tables
    private RuleTable<float> _minInteractionRadii;
    private RuleTable<float> _maxInteractionRadii;
    private RuleTable<float> _attractionFactors;

    // Physics factors
    private float _timeStepFactor = 0.007f;
    private float _repulsionFactor = 1.0f;
    private float _frictionFactor = 0.9f;

    public ParticleTypeCollection ParticleTypeCollection => _particleTypeCollection;
    public List<Particle> Particles => _particles;

    public Space(int width, int height, int particleTypesCount, int particlesCount)
    {
        _random = Random.Shared;
        _width = width;
        _height = height;
        _particleTypeCollection = new ParticleTypeCollection();
        _particles = new List<Particle>(particlesCount);
        _minInteractionRadii = new RuleTable<float>(particleTypesCount);
        _maxInteractionRadii = new RuleTable<float>(particleTypesCount);
        _attractionFactors = new RuleTable<float>(particleTypesCount);

        CreateRandomParticleTypes(particleTypesCount);
        CreateRandomParticles(particlesCount);
        CreateRandomMinInteractionRadii(30.0f, 60.0f);
        CreateRandomMaxInteractionRadii(90.0f, 150.0f);
        CreateRandomAttractionFactors(-1.0f, 1.0f);

        float cellSize = _maxInteractionRadii.Sum / _maxInteractionRadii.ValuesCount;
        int defaultCellCapacity = (int)(
            Math.Ceiling((double)_height / cellSize) * Math.Ceiling((double)_width / cellSize));
        _spatialHashmap = new SpatialHashmap(width, height, cellSize, defaultCellCapacity);
    }

    public void Update(TimeSpan elapsedTime)
    {
        float dt = (float)elapsedTime.TotalMilliseconds * _timeStepFactor;
        float dx, dy;
        float accX, accY, force;
        float distance, distanceSquared;
        float minInteractionRadius, maxInteractionRadius, attractionFactor;
        List <SpatialHashCell> neighboringCells = new(9);
        Particle p1, p2;

        // Partition with the position of particles
        _spatialHashmap.Partition(_particles);

        // Update particle velocities
        foreach (SpatialHashCell cell in _spatialHashmap)
        {
            if (cell.Count == 0) { continue; }

            // Get neighboring cells of current cell
            _spatialHashmap.GetNeighboringCellIndices(cell.X, cell.Y, neighboringCells);

            // Traverse cells -> neighboring_cells -> particles
            foreach (int pIndex1 in cell)
            {
                p1 = _particles[pIndex1];
                accX = 0; accY = 0;

                foreach (SpatialHashCell nbrCell in neighboringCells)
                {
                    foreach (int pIndex2 in nbrCell)
                    {
                        if (pIndex2 == pIndex1) { continue; }
                        p2 = _particles[pIndex2];

                        dx = p2.Position.X - p1.Position.X;
                        dy = p2.Position.Y - p1.Position.Y;
                        distanceSquared = dx * dx + dy * dy;
                        maxInteractionRadius = _maxInteractionRadii[p1.TypeId, p2.TypeId];

                        // Accumulate accelerations
                        if (distanceSquared <= maxInteractionRadius * maxInteractionRadius)
                        {
                            distance = (float)Math.Sqrt(distanceSquared);
                            minInteractionRadius = _minInteractionRadii[p1.TypeId, p2.TypeId];
                            attractionFactor = _attractionFactors[p1.TypeId, p2.TypeId];
                            force = ComputeForce(distance, attractionFactor, minInteractionRadius, maxInteractionRadius);
                            accX += force * dx / distance;
                            accY += force * dy / distance;
                        }
                    }
                }

                p1.Velocity = new Vector2(
                    _frictionFactor * p1.Velocity.X + accX * dt,
                    _frictionFactor * p1.Velocity.Y + accY * dt);
            }
        }

        UpdateParticlePositions(dt);
    }

    private void UpdateParticlePositions(float dt)
    {
        float posX, posY;

        foreach (Particle p in _particles)
        {
            posX = p.Position.X + p.Velocity.X * dt;
            posY = p.Position.Y + p.Velocity.Y * dt;

            if (posX < 0)
            {
                posX = 0;
            }
            else if (posX > _width)
            {
                posX = _width;
            }
            if (posY < 0)
            {
                posY = 0;
            }
            else if (posY > _height)
            {
                posY = _height;
            }

            p.Position = new Vector2(posX, posY);
        }
    }

    private void CreateRandomParticleTypes(int particleTypesCount)
    {
        if (particleTypesCount <= 0) { return; }

        for (int i = 0; i < particleTypesCount; i++)
        {
            _particleTypeCollection.AddNewType(_random.NextColor());
        }
    }

    private void CreateRandomParticles(int particlesCount)
    {
        int typesCount = _particleTypeCollection.Count;
        if (particlesCount <= 0 || typesCount == 0) { return; }

        for (int i = 0; i < particlesCount; i++)
        {
            _particles.Add(new Particle(
                _random.Next(typesCount),
                CreateRandomPosition(edgeOffset: 50),
                Vector2.Zero));
        }
    }

    public void CreateRandomMinInteractionRadii(float minValue, float maxValue)
    {
        int ruleTableCapacity = _particleTypeCollection.Count * _particleTypeCollection.Count;
        if (ruleTableCapacity == 0) { return; }

        List<float> radii = new List<float>(ruleTableCapacity);

        for (int i = 0; i < ruleTableCapacity; i++)
        {
            radii.Add((float)_random.NextDouble() * (maxValue - minValue) + minValue);
        }
        _minInteractionRadii.FillValues(radii);
    }

    public void CreateRandomMaxInteractionRadii(float minValue, float maxValue)
    {
        int ruleTableCapacity = _particleTypeCollection.Count * _particleTypeCollection.Count;
        if (ruleTableCapacity == 0) { return; }

        List<float> radii = new List<float>(ruleTableCapacity);

        for (int i = 0; i < ruleTableCapacity; i++)
        {
            radii.Add((float)_random.NextDouble() * (maxValue - minValue) + minValue);
        }
        _maxInteractionRadii.FillValues(radii);
    }

    public void CreateRandomAttractionFactors(float minValue, float maxValue)
    {
        int ruleTableCapacity = _particleTypeCollection.Count * _particleTypeCollection.Count;
        if (ruleTableCapacity == 0) { return; }

        List<float> factors = [];

        for (int i = 0; i < ruleTableCapacity; i++)
        {
            factors.Add((float)_random.NextDouble() * (maxValue - minValue) + minValue);
        }
        _attractionFactors.FillValues(factors);
    }

    private Vector2 CreateRandomPosition(int edgeOffset = 0)
    {
        return new Vector2(
            _random.Next(edgeOffset, _width - edgeOffset),
            _random.Next(edgeOffset, _height - edgeOffset));
    }

    /// <summary>
    /// Compute the force scalar between two particles
    /// </summary>
    /// <param name="distance">Distance between two particles.</param>
    /// <param name="a">Attraction factor.</param>
    /// <param name="minRadius">Minimum interaction radius.</param>
    /// <param name="maxRadius">Maximum interaction radius.</param>
    /// <returns>Force scalar between two particles.</returns>
    private float ComputeForce(float distance,
                               float a,
                               float minRadius,
                               float maxRadius)
    {
        // Repulsion case (particles are too close each other)
        if (distance <= minRadius)
        {
            return _repulsionFactor * (distance / minRadius - 1);
        }

        // Attraction case (distance is between minInteractionRadius and maxInteractionRadius)
        if (minRadius < distance && distance <= maxRadius)
        {
            return a * (1 - Math.Abs(2 * distance - minRadius - maxRadius) / (maxRadius - minRadius));
        }

        // The distance is out of maxRadius
        return 0;
    }
}
