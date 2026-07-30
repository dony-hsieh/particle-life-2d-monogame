using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Simulation.Collections;
using ParticleLife2D.DesktopGL.Simulation.Types;
using System;
using System.Collections.Generic;

namespace ParticleLife2D.DesktopGL.Simulation;

public class Space
{
    // Space info
    private int _width;
    private int _height;
    private int _halfWidth;
    private int _halfHeight;
    private bool _wrappedBoundary = true;

    // Particle collections
    private ParticleTypeCollection _particleTypeCollection;
    private List<Particle> _particles;

    // Space partition
    private UniformGrid _uniformGrid;

    // Rule tables
    private RuleTable<float> _minInteractionRadii;
    private RuleTable<float> _maxInteractionRadii;
    private RuleTable<float> _attractionFactors;
    private RuleTable<float> _densityWeights;

    // Physics factors
    private float _minNonZeroDistanceValue = 0.001f;
    private float _timeStepFactor = 6.0f;
    private float _repulsionFactor = 1.0f;
    private float _frictionFactor = 0.9f;
    private float _minDensityThreshold = 50.0f;  // 50.0f
    private float _maxDensityThreshold = 80.0f;  // 80.0f

    public int Width => _width;
    public int Height => _height;
    public ParticleTypeCollection ParticleTypeCollection => _particleTypeCollection;
    public List<Particle> Particles => _particles;

    public RuleTable<float> AttractionFactors => _attractionFactors;

    public Space(int width, int height, int particleTypeNumber, int particleNumber)
    {
        _width = width;
        _height = height;
        _halfWidth = width / 2;
        _halfHeight = height / 2;

        _particleTypeCollection = Randomizer.CreateParticleTypeCollection(particleTypeNumber);
        _particles = Randomizer.CreateParticles(particleNumber, _particleTypeCollection, _width, _height);
        _minInteractionRadii = new RuleTable<float>(particleTypeNumber, 30.0f, 60.0f);
        _maxInteractionRadii = new RuleTable<float>(particleTypeNumber, 90.0f, 150.0f);
        _attractionFactors = new RuleTable<float>(particleTypeNumber, -1.0f, 1.0f);
        _densityWeights = new RuleTable<float>(particleTypeNumber, 0.0f, 1.0f);

        Randomizer.FillRuleTable(_minInteractionRadii, 30.0f, 60.0f);
        Randomizer.FillRuleTable(_maxInteractionRadii, 90.0f, 150.0f);
        Randomizer.FillRuleTable(_attractionFactors, -1.0f, 1.0f);
        CreateDensityWeights();

        float cellSize = _maxInteractionRadii.Sum / _maxInteractionRadii.ValueCapacity;
        _uniformGrid = new UniformGrid(width, height, cellSize, particleNumber)
        {
            WrappedBoundary = _wrappedBoundary
        };
    }

    public void Update(float dt)
    {
        // Variables for updating velocity
        float dx, dy, accX, accY, force;
        float distance, distanceSquared;
        float minInteractionRadius, maxInteractionRadius, attractionFactor;
        float localDensity, densityRegulationFactor;
        ReadOnlySpan<int> neighboringCells;
        Particle p1, p2;

        // Variables for updating position
        float posX, posY;

        // Adjust the scale of deltatime
        dt *= _timeStepFactor;

        // Partition with the position of particles
        _uniformGrid.Partition(_particles, _particles.Count);

        /***************************************/
        /****** Phase 1 : update velocity ******/
        /***************************************/
        for (int cellIndex = 0; cellIndex < _uniformGrid.CellCount; cellIndex++)
        {
            if (_uniformGrid.GetParticleCountOfCell(cellIndex) == 0) { continue; }

            // Get neighboring cells of current cell
            neighboringCells = _uniformGrid.GetNeighboringCells(cellIndex);

            // Traverse particles of current cell
            foreach (int pIndex1 in _uniformGrid.GetParticleIndices(cellIndex))
            {
                p1 = _particles[pIndex1];
                accX = 0.0f; accY = 0.0f;
                localDensity = 0.0f;

                // Compute density regulation factor according to local densities of last frame
                densityRegulationFactor = ComputeDensityRegulationFactor(p1.LocalDensity);

                // Traverse neighboring cells of current cell
                foreach (int nbrCellIndex in neighboringCells)
                {
                    // Traverse particles in current neighboring cell
                    foreach (int pIndex2 in _uniformGrid.GetParticleIndices(nbrCellIndex))
                    {
                        if (pIndex2 == pIndex1) { continue; }

                        p2 = _particles[pIndex2];
                        dx = p2.Position.X - p1.Position.X;
                        dy = p2.Position.Y - p1.Position.Y;

                        // Ensure nearest distance between p1 and p2 even in wrapped boundary space
                        if (dx > _halfWidth) { dx -= _width; }
                        else if (dx < -_halfWidth) { dx += _width; }
                        if (dy > _halfHeight) { dy -= _height; }
                        else if (dy < -_halfHeight) { dy += _height; }

                        distanceSquared = dx * dx + dy * dy;
                        maxInteractionRadius = _maxInteractionRadii[p1.TypeId, p2.TypeId];

                        // Accumulate accelerations
                        if (distanceSquared <= maxInteractionRadius * maxInteractionRadius)
                        {
                            // The distance cannot be zero
                            distance = Math.Max((float)Math.Sqrt(distanceSquared), _minNonZeroDistanceValue);
                            minInteractionRadius = _minInteractionRadii[p1.TypeId, p2.TypeId];
                            attractionFactor = _attractionFactors[p1.TypeId, p2.TypeId];

                            // Apply repulsion density factor
                            if (attractionFactor > 0.0f)
                            {
                                attractionFactor *= densityRegulationFactor;
                            }

                            // Compute force and acceleration 
                            force = ComputeForce(distance, attractionFactor, minInteractionRadius, maxInteractionRadius);
                            accX += force * dx / distance;
                            accY += force * dy / distance;

                            // Accumulate local density
                            localDensity += (1.0f - distance / maxInteractionRadius) * _densityWeights[p1.TypeId, p2.TypeId];
                        }
                    }
                }

                // Compute new velocity
                p1.Velocity = new Vector2(
                    _frictionFactor * p1.Velocity.X + accX * dt,
                    _frictionFactor * p1.Velocity.Y + accY * dt);

                // Update local density
                p1.LocalDensity = p1.LocalDensity * 0.2f + localDensity * 0.8f;
            }
        }

        /***************************************/
        /****** Phase 2 : update position ******/
        /***************************************/
        foreach (Particle p in _particles)
        {
            posX = p.Position.X + p.Velocity.X * dt;
            posY = p.Position.Y + p.Velocity.Y * dt;

            // Check bounds
            if (posX < 0)
            {
                posX = !_wrappedBoundary ? 0 : posX + _width;
            }
            else if (posX > _width)
            {
                posX = !_wrappedBoundary ? _width : posX - _width;
            }

            if (posY < 0)
            {
                posY = !_wrappedBoundary ? 0 : posY + _height;
            }
            else if (posY > _height)
            {
                posY = !_wrappedBoundary ? _height : posY - _height;
            }

            p.Position = new Vector2(posX, posY);
        }
    }

    private void CreateDensityWeights()
    {
        List<float> values = new(_densityWeights.ValueCapacity);

        for (int t1 = 0; t1 < _densityWeights.FieldCount; t1++)
        {
            for (int t2 = 0; t2 < _densityWeights.FieldCount; t2++)
            {
                if (t1 == t2)
                {
                    values.Add(1.0f);
                }
                else
                {
                    values.Add(0.5f);
                }
            }
        }

        _densityWeights.FillValues(values);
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
        return 0.0f;
    }

    /// <summary>
    /// Compute the factor of density regulation that adjust the strength of attraction factor
    /// according to the local density of a particle.
    /// </summary>
    /// <param name="localDensity">Local density of the particle.</param>
    /// <param name="minDensityThreshold">Second highest acceptable local density value.</param>
    /// <param name="maxDensityThreshold">The highest acceptable local density value.</param>
    /// <returns></returns>
    private float ComputeDensityRegulationFactor(float localDensity)
    {
        // Low density, attraction factor will not be affected
        if (localDensity < _minDensityThreshold)
        {
            return 1.0f;
        }

        // Very high density, attraction factor will decrease to zero
        if (localDensity >= _maxDensityThreshold)
        {
            return 0.0f;
        }

        // High density between minDensityThreshold and maxDensityThreshold,
        // attraction factor will decrease in proportion
        return (_maxDensityThreshold - localDensity) / (_maxDensityThreshold - _minDensityThreshold);
    }
}
