using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace ParticleLife2D.DesktopGL.Simulation.Collections;

public class RuleTable<ValueType> where ValueType : INumber<ValueType>
{
    private int _fieldsCount;
    private ValueType[,] _values;

    public int FieldsCount => _fieldsCount;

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
            _values[rowFieldIndex, colFieldIndex] = value;
        }
    }

    public RuleTable(int fieldsCount, IEnumerable<ValueType> values)
    {
        // Validate arguments
        if (fieldsCount <= 0)
        {
            throw new ArgumentException("The number of particle types ", nameof(fieldsCount));
        }

        int valuesCount = values.Count();

        if (valuesCount > fieldsCount * fieldsCount)
        {
            throw new ArgumentException(
                "The number of values ​​exceeds the maximum capacity of the table.", nameof(values));
        }

        // Initialization
        _fieldsCount = fieldsCount;
        _values = new ValueType[_fieldsCount, _fieldsCount];
        FillValues(values);
    }

    private void FillValues(IEnumerable<ValueType> values)
    {
        int row, col;
        int index = 0;

        foreach (ValueType value in values)
        {
            row = index / _fieldsCount;
            col = index % _fieldsCount;
            _values[row, col] = value;
            index++;
        }
        for (; index < _fieldsCount * _fieldsCount; index++)
        {
            row = index / _fieldsCount;
            col = index % _fieldsCount;
            _values[row, col] = ValueType.Zero;
        }
    }

    private void ValidateFieldIndex(int rowFieldIndex, int colFieldIndex)
    {
        if (rowFieldIndex >= _fieldsCount || colFieldIndex >= _fieldsCount
            || rowFieldIndex < 0 || colFieldIndex < 0)
        {
            throw new IndexOutOfRangeException("RowFieldIndex and ColFieldIndex are out of bound.");
        }
    }
}
