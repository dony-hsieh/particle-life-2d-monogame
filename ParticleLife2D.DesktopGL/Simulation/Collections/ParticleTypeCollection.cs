using Microsoft.Xna.Framework;
using System;

namespace ParticleLife2D.DesktopGL.Simulation.Collections;

public class ParticleTypeCollection
{
    /**
     * Keep a Color array, and use its index value as the id of particle types.
     */
    private static readonly int DefaultCapacity = 4;
    private int _count;
    private Color[] _colors;

    public int Count => _count;

    public ParticleTypeCollection()
    {
        _count = 0;
        _colors = new Color[DefaultCapacity];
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

    public void AddNewType(Color color)
    {
        EnsureSufficientCapacity();
        _colors[_count] = color;
        _count++;
    }

    public Color GetColor(int particleTypeId)
    {
        ValidateParticleTypeId(particleTypeId);
        return _colors[particleTypeId];
    }

    public void SetColor(int particleTypeId, Color color)
    {
        ValidateParticleTypeId(particleTypeId);
        _colors[particleTypeId] = color;
    }

    public void RemoveType(int particleType)
    {
        if (particleType < _count && particleType >= 0)
        {
            for (int i = particleType; i < _count - 1; i++)
            {
                _colors[i] = _colors[i + 1];
            }

            _count--;
            _colors[_count] = default;
        }
    }

    public void Clear()
    {
        _count = 0;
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
            int capacity = (_colors.Length == 0) ? DefaultCapacity : (_colors.Length * 2);
            Color[] array = new Color[capacity];

            Array.Copy(_colors, 0, array, 0, _count);
            _colors = array;
        }
    }
}
