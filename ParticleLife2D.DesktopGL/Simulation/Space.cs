using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Extensions;
using ParticleLife2D.DesktopGL.Simulation.Collections;
using ParticleLife2D.DesktopGL.Simulation.Types;
using System;
using System.Collections.Generic;
using System.Linq;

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
    private Collections.SpatialHashmap _spatialHashmap;

    // Rule matrices
    private RuleTable<int> _minInteractionRadii;
    private RuleTable<int> _maxInteractionRadii;
    private RuleTable<float> _attractionFactors;

    public bool WrappedBoundary { get; set; } = false;
    public ParticleTypeCollection ParticleTypeCollection => _particleTypeCollection;
    public List<Particle> Particles => _particles;

    public Space(int width, int height, int particleTypesCount, int particlesCount)
    {
        _random = Random.Shared;

        _width = width;
        _height = height;

        _particles = new List<Particle>(particlesCount);
        _particleTypeCollection = new ParticleTypeCollection();

        CreateRandomParticleTypes(particleTypesCount);
        CreateRandomParticles(particlesCount);

        // TODO : SpatialHashmap 的 CellSize 設定為為 MaxInteractionRadii 的平均值，
        // DefaultCellCapacity 設定為 (總粒子數 / 總Cell數)
        _spatialHashmap = new Collections.SpatialHashmap(width, height, 30, 16);
    }

    public void Update(TimeSpan elapsedTime)
    {
        float squaredDistance;
        float force;
        float minInteractionRadius;
        float maxInteractionRadius;
        float attractionFactor;

        //_spatialHashmap.Initialize(Particles);

        //foreach (Particle p in Particles)
        //{
        //    var searchableParticles = _spatialHashmap.GetSearchableParticles(p);
        //    if (searchableParticles == null) { continue; }

        //    Vector2 acceleration = Vector2.Zero;

        //    foreach (Particle np in searchableParticles)
        //    {
        //        if (np == p) { continue; }

        //        squaredDistance = Vector2.DistanceSquared(p.Position, np.Position);
        //        minInteractionRadius = _minInteractionRadii.GetValue(p.TypeId.Id, np.TypeId.Id);
        //        maxInteractionRadius = _maxInteractionRadii.GetValue(p.TypeId.Id, np.TypeId.Id);
        //        attractionFactor = _attractionFactors.GetValue(p.TypeId.Id, np.TypeId.Id);

        //        if (squaredDistance > maxInteractionRadius * maxInteractionRadius)
        //        {
        //            continue;
        //        }

        //        force = ComputeForce(
        //            squaredDistance,
        //            minInteractionRadius,
        //            maxInteractionRadius,
        //            attractionFactor);

        //        acceleration += force * (np.Position - p.Position);
        //    }

        //    p.Velocity = (_frictionFactor * p.Velocity) + (float)elapsedTime.TotalSeconds * acceleration;
        //    p.Position += (float)elapsedTime.TotalSeconds * p.Velocity;

        //    if (WrappedBoundary)
        //    {
        //        if (p.Position.X > _width)
        //        {
        //            p.Position = new Vector2(p.Position.X - _width, p.Position.Y);
        //        }
        //        else if (p.Position.X < 0)
        //        {
        //            p.Position = new Vector2(p.Position.X + _width, p.Position.Y);
        //        }

        //        if (p.Position.Y > _height)
        //        {
        //            p.Position = new Vector2(p.Position.X, p.Position.Y - _height);
        //        }
        //        else if (p.Position.Y < 0)
        //        {
        //            p.Position = new Vector2(p.Position.X, p.Position.Y + _height);
        //        }
        //    }
        //}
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

    public void CreateInteractionRadii()
    {
        int typesCount = _particleTypeCollection.Count;
        if (typesCount == 0) { return; }

        Random rand = new();
        List<int> radiiValues = [];
        int i;

        // Minimum interaction radii
        // Range is (30, 60)
        for (i = 0; i < typesCount * typesCount; i++)
        {
            radiiValues.Add(rand.Next(25, 50+1));
        }
        _minInteractionRadii = new RuleTable<int>(typesCount, radiiValues);

        // Maximum interaction radii
        // Range is (90, 150)
        radiiValues.Clear();
        for (i = 0; i < typesCount * typesCount; i++)
        {
            radiiValues.Add(rand.Next(100, 150+1));
        }
        _maxInteractionRadii = new RuleTable<int>(typesCount, radiiValues);
    }

    public void CreateAttractionFactors()
    {
        int typesCount = _particleTypeCollection.Count;
        if (typesCount == 0) { return; }

        Random rand = new();
        List<float> values = [];

        // Range is (-1.0, 1.0)
        for (int i = 0; i < typesCount * typesCount; i++)
        {
            values.Add((float)rand.NextDouble() * 2 + (-1));
        }
        _attractionFactors = new RuleTable<float>(typesCount, values);
    }

    private Vector2 CreateRandomPosition(int edgeOffset = 0)
    {
        return new Vector2(
            _random.Next(edgeOffset, _width - edgeOffset),
            _random.Next(edgeOffset, _height - edgeOffset));
    }

    // TODO : 力函數的公式最好還是調整到像素尺度，並且適用平方距離參數
    private float ComputeForce(float squaredDistance,
                               float minInteractionRadius,
                               float maxInteractionRadius,
                               float attractionFactor)
    {
        float beta = minInteractionRadius / maxInteractionRadius;
        float r = squaredDistance / (maxInteractionRadius * maxInteractionRadius);

        if (r < beta)
        {
            return (r / beta) - 1;
        }
        else if (beta < r && r < 1)
        {
            return attractionFactor * (1 - (Math.Abs(2 * r - 1 - beta) / (1 - beta)));
        }
        else
        {
            return 0;
        }
    }
}
