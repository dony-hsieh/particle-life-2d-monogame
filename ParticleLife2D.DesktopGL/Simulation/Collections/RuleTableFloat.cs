using ParticleLife2D.DesktopGL.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ParticleLife2D.DesktopGL.Simulation.Collections;

public class RuleTableFloat : IReadOnlyRuleTableFloat
{
    private int _fieldCount;
    private float[,] _values;
    private float _lowerBound;
    private float _upperBound;

    public int FieldCount => _fieldCount;
    public int ValueCapacity => _fieldCount * _fieldCount;
    public float UpperBound => _upperBound;
    public float LowerBound => _lowerBound;
    public float Max => GetMax();
    public float Min => GetMin();
    public float Sum => GetSum();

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
            _values[rowFieldIndex, colFieldIndex] = Clamp(value);
        }
    }

    public RuleTableFloat(int fieldsCount, float lowerBound, float upperBound)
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
        _values = new float[_fieldCount, _fieldCount];
        _lowerBound = lowerBound;
        _upperBound = upperBound;

        if (0.0f < _lowerBound)
        {
            FillValues(_lowerBound);
        }
        else if (0.0f > _upperBound)
        {
            FillValues(_upperBound);
        }
    }

    public RuleTableFloat(int fieldsCount, float lowerBound, float upperBound, IEnumerable<float> initialValues)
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
        _values = new float[_fieldCount, _fieldCount];
        _lowerBound = lowerBound;
        _upperBound = upperBound;

        FillValues(initialValues);
    }

    public RuleTableFloat(int fieldsCount, float lowerBound, float upperBound, float initialValue)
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
        _values = new float[_fieldCount, _fieldCount];
        _lowerBound = lowerBound;
        _upperBound = upperBound;

        FillValues(initialValue);
    }

    public void FillValues(IEnumerable<float> values)
    {
        int valuesCount = values.Count();
        if (valuesCount > _fieldCount * _fieldCount)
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
            _values[row, col] = Clamp(value);
            index++;
        }
    }

    public void FillValues(float value)
    {
        float inValue = Clamp(value);

        for (int row = 0; row < _fieldCount; row++)
        {
            for (int col = 0; col < _fieldCount; col++)
            {
                _values[row, col] = inValue;
            }
        }
    }

    public void FillRandomValues()
    {
        for (int row = 0; row < _fieldCount; row++)
        {
            for (int col = 0; col < _fieldCount; col++)
            {
                _values[row, col] = (float)Random.Shared.NextDouble(_lowerBound, _upperBound);
            }
        }
    }

    public float GetNormalizedValue(int rowFieldIndex, int colFieldIndex)
    {
        ValidateFieldIndex(rowFieldIndex, colFieldIndex);

        return (_values[rowFieldIndex, colFieldIndex] - _lowerBound) / (_upperBound - _lowerBound);
    }

    public void ExtendFields(int number = 1)
    {
        if (number < 0)
        {
            throw new ArgumentException("The number of extended fields cannot be negative.", nameof(number));
        }
        if (number == 0)
        {
            return;
        }

        int newFieldCount = _fieldCount + number;
        float[,] newArray = new float[newFieldCount, newFieldCount];

        for (int row = 0; row < newFieldCount; row++)
        {
            for (int col = 0; col < newFieldCount; col++)
            {
                // Copy original data to new array
                if (row < _fieldCount && col < _fieldCount)
                {
                    newArray[row, col] = _values[row, col];
                    continue;
                }

                // Random values for extended space
                newArray[row, col] = (float)Random.Shared.NextDouble(_lowerBound, _upperBound);
            }
        }

        _fieldCount = newFieldCount;
        _values = newArray;
    }

    public void ShrinkFields(int number = 1)
    {
        if (number < 0)
        {
            throw new ArgumentException("The number of extended fields cannot be negative.", nameof(number));
        }
        if (number == 0 || _fieldCount <= 1 || number >= _fieldCount)
        {
            return;
        }

        int newFieldCount = _fieldCount - number;
        float[,] newArray = new float[newFieldCount, newFieldCount];

        for (int row = 0; row < newFieldCount; row++)
        {
            for (int col = 0; col < newFieldCount; col++)
            {
                // Copy original data to new array
                newArray[row, col] = _values[row, col];
            }
        }

        _fieldCount = newFieldCount;
        _values = newArray;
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

    private float GetMax()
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

    private float GetMin()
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

    private float GetSum()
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

    private float Clamp(float value)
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
