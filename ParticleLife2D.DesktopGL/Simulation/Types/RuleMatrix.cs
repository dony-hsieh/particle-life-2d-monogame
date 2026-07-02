using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace ParticleLife2D.DesktopGL.Simulation.Types;

public class RuleMatrix<ValueType> where ValueType : INumber<ValueType>
{
    // [particleType] => index
    private Dictionary<int, int> _particleTypeIndexMapping;
    private ValueType[] _values;
    private int _particleTypesCount;

    public RuleMatrix(IEnumerable<int> particleTypes, IEnumerable<ValueType> values)
    {
        int particleTypesCount = particleTypes.Count();
        int valuesCount = values.Count();
        int matrixCapacity = particleTypesCount * particleTypesCount;

        if (particleTypesCount == 0)
        {
            throw new ArgumentException("Given particleTypes cannot be empty.");
        }
        if (valuesCount > matrixCapacity)
        {
            throw new ArgumentException("The given number of values ​​exceeds the maximum capacity of the matrix.");
        }

        _particleTypeIndexMapping = [];
        _values = new ValueType[matrixCapacity];

        foreach ((int index, int particleType) in particleTypes.Index())
        {
            if (_particleTypeIndexMapping.ContainsKey(particleType))
            {
                throw new ArgumentException("The given particleTypes cannot contain duplicates.");
            }
            _particleTypeIndexMapping[particleType] = index;
        }
        _particleTypesCount = _particleTypeIndexMapping.Count;

        int valueIndex = 0;
        foreach (ValueType value in values)
        {
            _values[valueIndex] = value;
            valueIndex++;
        }
        for (; valueIndex < matrixCapacity; valueIndex++)
        {
            _values[valueIndex] = ValueType.Zero;
        }
    }

    public ValueType GetValue(int rowParticleType, int colParticleType)
    {
        if (_particleTypeIndexMapping.TryGetValue(rowParticleType, out int rIndex)
            && _particleTypeIndexMapping.TryGetValue(colParticleType, out int cIndex))
        {
            return _values[rIndex * _particleTypesCount + cIndex];
        }

        return ValueType.Zero;
    }

    public void SetValue(int rowParticleType, int colParticleType, ValueType value)
    {
        if (_particleTypeIndexMapping.TryGetValue(rowParticleType, out int rIndex)
            && _particleTypeIndexMapping.TryGetValue(colParticleType, out int cIndex))
        {
            _values[rIndex * _particleTypesCount + cIndex] = value;
        }
    }
}
