using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace ParticleLife2D.DesktopGL.Simulation.Collections;

public class RuleTable<ValueType> where ValueType : INumber<ValueType>
{
    private int _fieldCount;
    private ValueType[,] _values;
    private ValueType _lowerBound;
    private ValueType _upperBound;

    public int FieldCount => _fieldCount;
    public int ValueCapacity => _fieldCount * _fieldCount;
    public ValueType UpperBound => _upperBound;
    public ValueType LowerBound => _lowerBound;
    public ValueType Max => GetMax();
    public ValueType Min => GetMin();
    public ValueType Sum => GetSum();


    public ValueType this[int rowFieldIndex, int colFieldIndex]
    {
        get
        {
            ValidateFieldIndex(rowFieldIndex, colFieldIndex);
            return _values[rowFieldIndex, colFieldIndex];
        }
        set
        {
            ValidateFieldIndex(rowFieldIndex, colFieldIndex);
            _values[rowFieldIndex, colFieldIndex] = Clamp(value);
        }
    }

    public RuleTable(int fieldsCount, ValueType lowerBound, ValueType upperBound)
    {
        // Validate arguments
        if (fieldsCount <= 0)
        {
            throw new ArgumentException("The number of particle types ", nameof(fieldsCount));
        }
        if (lowerBound >= upperBound)
        {
            throw new ArgumentException("The minValue must be less than the maxValue.");
        }

        // Initialization
        _fieldCount = fieldsCount;
        _values = new ValueType[_fieldCount, _fieldCount];
        _lowerBound = lowerBound;
        _upperBound = upperBound;

        if (Clamp(ValueType.Zero) != ValueType.Zero)
        {
            FillValues(lowerBound);
        }
    }

    public RuleTable(int fieldsCount, ValueType lowerBound, ValueType upperBound, IEnumerable<ValueType> values)
    {
        // Validate arguments
        if (fieldsCount <= 0)
        {
            throw new ArgumentException("The number of particle types ", nameof(fieldsCount));
        }
        if (lowerBound >= upperBound)
        {
            throw new ArgumentException("The minValue must be less than the maxValue.");
        }

        // Initialization
        _fieldCount = fieldsCount;
        _values = new ValueType[_fieldCount, _fieldCount];
        _lowerBound = lowerBound;
        _upperBound = upperBound;

        FillValues(values);
    }

    public void FillValues(IEnumerable<ValueType> values)
    {
        int valuesCount = values.Count();
        if (valuesCount > _fieldCount * _fieldCount)
        {
            throw new ArgumentException(
                "The number of values ​​exceeds the maximum capacity of the table.", nameof(values));
        }

        int row, col;
        int index = 0;

        foreach (ValueType value in values)
        {
            row = index / _fieldCount;
            col = index % _fieldCount;
            _values[row, col] = Clamp(value);
            index++;
        }
    }

    public void FillValues(ValueType value)
    {
        ValueType inValue = Clamp(value);

        for (int row = 0; row < _fieldCount; row++)
        {
            for (int col = 0; col < _fieldCount; col++)
            {
                _values[row, col] = inValue;
            }
        }
    }

    public ValueType GetNormalizedValue(int rowFieldIndex, int colFieldIndex)
    {
        ValidateFieldIndex(rowFieldIndex, colFieldIndex);

        return (_values[rowFieldIndex, colFieldIndex] - _lowerBound) / (_upperBound - _lowerBound);
    }

    private void ValidateFieldIndex(int rowFieldIndex, int colFieldIndex)
    {
        if (rowFieldIndex >= _fieldCount
            || colFieldIndex >= _fieldCount
            || rowFieldIndex < 0
            || colFieldIndex < 0)
        {
            throw new IndexOutOfRangeException("RowFieldIndex and ColFieldIndex are out of bound.");
        }
    }

    private ValueType GetMax()
    {
        ValueType max = _values[0, 0];

        for (int row = 0; row < _fieldCount; row++)
        {
            for (int col = 0; col < _fieldCount; col++)
            {
                if (_values[row, col] > max)
                {
                    max = _values[row, col];
                }
            }
        }

        return max;
    }

    private ValueType GetMin()
    {
        ValueType min = _values[0, 0];

        for (int row = 0; row < _fieldCount; row++)
        {
            for (int col = 0; col < _fieldCount; col++)
            {
                if (_values[row, col] < min)
                {
                    min = _values[row, col];
                }
            }
        }

        return min;
    }

    private ValueType GetSum()
    {
        ValueType sum = ValueType.Zero;

        for (int row = 0; row < _fieldCount; row++)
        {
            for (int col = 0; col < _fieldCount; col++)
            {
                sum += _values[row, col];
            }
        }

        return sum;
    }

    private ValueType Clamp(ValueType value)
    {
        if (value < _lowerBound)
        {
            return _lowerBound;
        }

        if (value > _upperBound)
        {
            return _upperBound;
        }

        return value;
    }
}
