using Microsoft.Xna.Framework;
using System;

namespace ParticleLife2D.Core.Simulation.Collections;

public class ParticleTypeCollection : IReadOnlyParticleTypeCollection
{
    private int _count;
    private Color[] _colors;

    public int Count => _count;

    public Color this[int particleTypeId]
    {
        get
        {
            ValidateParticleTypeId(particleTypeId);
            return _colors[particleTypeId];
        }
        set
        {
            ValidateParticleTypeId(particleTypeId);
            _colors[particleTypeId] = value;
        }
    }

    public ParticleTypeCollection()
    {
        _count = 0;
        _colors = new Color[8];
    }

    public ParticleTypeCollection(int capacity)
    {
        if (capacity <= 0)
        {
            throw new ArgumentException("The number of particle types cannot be empty.", nameof(capacity));
        }

        _count = 0;
        _colors = new Color[capacity];
    }

    public ParticleTypeCollection(Color[] colors)
    {
        _count = colors.Length;
        _colors = new Color[Math.Max(8, _count)];
        Array.Copy(colors, _colors, _count);
    }

    public void AddNewType(Color color)
    {
        EnsureSufficientCapacity();
        _colors[_count] = color;
        _count++;
    }

    public void RemoveLastType()
    {
        if (_count > 0)
        {
            _count--;
            _colors[_count] = default;
        }
    }

    public void Clear()
    {
        _count = 0;
    }

    public Color[] GetColorArray()
    {
        Color[] copyColors = new Color[_count];
        Array.Copy(_colors, copyColors, _count);
        return copyColors;
    }

    private void ValidateParticleTypeId(int particleTypeId)
    {
        if (particleTypeId >= _count || particleTypeId < 0)
        {
            throw new IndexOutOfRangeException("Given particle type id is not existed.");
        }
    }

    private void EnsureSufficientCapacity()
    {
        if (_count == _colors.Length)
        {
            int capacity = 2 * _colors.Length;
            Color[] array = new Color[capacity];

            Array.Copy(_colors, 0, array, 0, _count);
            _colors = array;
        }
    }
}
