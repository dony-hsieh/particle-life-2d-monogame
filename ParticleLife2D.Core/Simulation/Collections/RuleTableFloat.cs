using System;
using System.Collections.Generic;

namespace ParticleLife2D.Core.Simulation.Collections;

public class RuleTableFloat : IReadOnlyRuleTableFloat
{
    private int _fieldCount;
    private float[,] _values;
    private float _lowerBound;
    private float _upperBound;

    public int FieldCount => _fieldCount;
    public int Capacity => _fieldCount * _fieldCount;
    public float LowerBound => _lowerBound;
    public float UpperBound => _upperBound;

    public float this[int rowFieldIndex, int colFieldIndex]
    {
        get
        {
            ValidateFieldIndex(rowFieldIndex, colFieldIndex);
            return _values[rowFieldIndex, colFieldIndex];
        }
        set
        {
            ValidateFieldIndex(rowFieldIndex, colFieldIndex);
            _values[rowFieldIndex, colFieldIndex] = Math.Clamp(value, _lowerBound, _upperBound);
        }
    }

    public RuleTableFloat(int fieldCount, float lowerBound, float upperBound)
    {
        // Validate arguments
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(fieldCount, 0);
        if (lowerBound > upperBound)
        {
            throw new ArgumentException("The lower bound cannot be greater than the upper bound.", nameof(lowerBound));
        }

        // Initialization
        _fieldCount = fieldCount;
        _values = new float[_fieldCount, _fieldCount];
        _lowerBound = lowerBound;
        _upperBound = upperBound;

        if (default(float) < _lowerBound)
        {
            Fill(_lowerBound);
        }
        else if (default(float) > _upperBound)
        {
            Fill(_upperBound);
        }
    }

    public void Fill(IReadOnlyCollection<float> values)
    {
        if (values.Count > _fieldCount * _fieldCount)
        {
            throw new ArgumentException(
                "The number of values ​​exceeds the maximum capacity of the table.", nameof(values));
        }

        int row, col;
        int index = 0;

        foreach (float value in values)
        {
            row = index / _fieldCount;
            col = index % _fieldCount;
            _values[row, col] = Math.Clamp(value, _lowerBound, _upperBound);
            index++;
        }
    }

    public void Fill(float value)
    {
        float inValue = Math.Clamp(value, _lowerBound, _upperBound);

        for (int row = 0; row < _fieldCount; row++)
        {
            for (int col = 0; col < _fieldCount; col++)
            {
                _values[row, col] = inValue;
            }
        }
    }

    public void Fill(float[,] values)
    {
        if (values.GetLength(0) != _fieldCount || values.GetLength(1) != _fieldCount)
        {
            throw new ArgumentException(
                "Both row and column length of values should be equal to FieldCount.",
                nameof(values));
        }

        for (int row = 0; row < _fieldCount; row++)
        {
            for (int col = 0; col < _fieldCount; col++)
            {
                _values[row, col] = Math.Clamp(values[row, col], _lowerBound, _upperBound);
            }
        }
    }

    public void SetValueBounds(float lowerBound, float upperBound)
    {
        if (lowerBound > upperBound)
        {
            throw new ArgumentException(
                "The lower bound cannot be greater than the upper bound.", nameof(lowerBound));
        }

        _lowerBound = lowerBound;
        _upperBound = upperBound;

        for (int row = 0; row < _fieldCount; row++)
        {
            for (int col = 0; col < _fieldCount; col++)
            {
                _values[row, col] = Math.Clamp(_values[row, col], _lowerBound, _upperBound);
            }
        }
    }

    public float GetNormalizedValue(int rowFieldIndex, int colFieldIndex)
    {
        ValidateFieldIndex(rowFieldIndex, colFieldIndex);

        return (_values[rowFieldIndex, colFieldIndex] - _lowerBound) / (_upperBound - _lowerBound);
    }

    public float GetMax()
    {
        float max = _values[0, 0];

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

    public float GetMin()
    {
        float min = _values[0, 0];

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

    public float GetSum()
    {
        float sum = 0.0f;

        for (int row = 0; row < _fieldCount; row++)
        {
            for (int col = 0; col < _fieldCount; col++)
            {
                sum += _values[row, col];
            }
        }

        return sum;
    }

    public float[,] GetValueMatrix()
    {
        float[,] copyValues = new float[_fieldCount, _fieldCount];

        for (int row = 0; row < _fieldCount; row++)
        {
            for (int col = 0; col < _fieldCount; col++)
            {
                copyValues[row, col] = _values[row, col];
            }
        }

        return copyValues;
    }

    public void Resize(int newFieldCount)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(newFieldCount, 0);

        if (newFieldCount == _fieldCount) { return; }

        float[,] newArray = new float[newFieldCount, newFieldCount];

        // Copy original data in the safe range to new array
        for (int row = 0; row < newFieldCount; row++)
        {
            for (int col = 0; col < newFieldCount; col++)
            {
                if (row < _fieldCount && col < _fieldCount)
                {
                    newArray[row, col] = _values[row, col];
                }
            }
        }

        _values = newArray;
        _fieldCount = newFieldCount;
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
}
