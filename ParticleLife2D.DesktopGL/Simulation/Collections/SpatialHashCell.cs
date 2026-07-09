using System;
using System.Collections;
using System.Collections.Generic;

namespace ParticleLife2D.DesktopGL.Simulation.Collections;

public class SpatialHashCell : IEnumerable<int>
{
    private static readonly int DefaultCapacity = 4;

    // Collection fields
    private int _count;
    private int[] _particleIndices;

    // Spatial coordinate
    private int _x;
    private int _y;

    public int Capacity => _particleIndices.Length;
    public int Count => _count;
    public int X => _x;
    public int Y => _y;

    public int this[int index]
    {
        get
        {
            ValidateIndex(index);
            return _particleIndices[index];
        }
        set
        {
            ValidateIndex(index);
            _particleIndices[index] = value;
        }
    }

    public SpatialHashCell(int x, int y)
    {
        _count = 0;
        _particleIndices = new int[DefaultCapacity];
        _x = x;
        _y = y;
    }

    public SpatialHashCell(int x, int y, int capacity)
    {
        if (capacity < 0)
        {
            throw new ArgumentException("Initial capacity cannot be negative.", nameof(capacity));
        }

        _count = 0;
        _particleIndices = new int[capacity];
        _x = x;
        _y = y;
    }

    public void Add(int particleIndex)
    {
        EnsureSufficientCapacity();
        _particleIndices[_count] = particleIndex;
        _count++;
    }

    public void Clear()
    {
        _count = 0;
    }

    private void ValidateIndex(int index)
    {
        if (index < 0 || index >= _count)
        {
            throw new IndexOutOfRangeException("Index is out of bounds.");
        }
    }

    private void EnsureSufficientCapacity()
    {
        if (_count == _particleIndices.Length)
        {
            int capacity = (_particleIndices.Length == 0) ? DefaultCapacity : (_particleIndices.Length * 2);
            int[] array = new int[capacity];

            Array.Copy(_particleIndices, 0, array, 0, _count);
            _particleIndices = array;
        }
    }

    public IEnumerator<int> GetEnumerator()
    {
        for (int i = 0; i < _count; i++)
        {
            yield return _particleIndices[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
