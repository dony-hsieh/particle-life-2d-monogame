using ParticleLife2D.DesktopGL.Simulation.Types;
using System;
using System.Collections;
using System.Collections.Generic;

namespace ParticleLife2D.DesktopGL.Simulation.Collections;

public class SpatialHashmap : IEnumerable<SpatialHashCell>
{
    private int _cellSize;
    private int _rowCells;
    private int _colCells;
    private bool _isEmpty;

    // 2D array holding integer arrays
    private SpatialHashCell[,] _cells;

    public int CellSize => _cellSize;
    public int XCount => _colCells;
    public int YCount => _rowCells;

    public SpatialHashmap(int spaceWidth, int spaceHeight, int cellSize, int? defaultCellCapacity = null)
    {
        _cellSize = cellSize;
        _rowCells = (int)Math.Ceiling((decimal)spaceHeight / _cellSize);
        _colCells = (int)Math.Ceiling((decimal)spaceWidth / _cellSize);
        _cells = new SpatialHashCell[_rowCells, _colCells];
        _isEmpty = true;

        // Initialize buckets
        if (defaultCellCapacity is int capacity)
        {
            if (capacity < 0)
            {
                throw new ArgumentException(
                    "Default capacity of buckets cannot be negative.", nameof(defaultCellCapacity));
            }

            for (int row = 0; row < _rowCells; row++)
            {
                for (int col = 0; col < _colCells; col++)
                {
                    _cells[row, col] = new SpatialHashCell(col, row, capacity);
                }
            }
        }
        else
        {
            for (int row = 0; row < _rowCells; row++)
            {
                for (int col = 0; col < _colCells; col++)
                {
                    _cells[row, col] = new SpatialHashCell(col, row);
                }
            }
        }
    }

    public void Partition(IEnumerable<Particle> particles)
    {
        if (!_isEmpty) { Clear(); }

        int particleIndex = -1;
        int cx, cy;

        foreach (Particle p in particles)
        {
            particleIndex++;

            cx = (int)Math.Floor(p.Position.X / _cellSize);
            cy = (int)Math.Floor(p.Position.Y / _cellSize);
            if (cx >= 0 && cx < _colCells && cy >= 0 && cy < _rowCells)
            {
                _cells[cy, cx].Add(particleIndex);
            }
        }

        _isEmpty = false;
    }

    public SpatialHashCell GetCell(int cellX, int cellY)
    {
        ValidateCellIndex(cellX, cellY);
        return _cells[cellY, cellX];
    }

    public IEnumerable<SpatialHashCell> GetNeighboringCells(int cellX, int cellY)
    {
        ValidateCellIndex(cellX, cellY);

        int ncX, ncY;

        for (int yOffset = -1; yOffset <= 1; yOffset++)
        {
            for (int xOffset = -1; xOffset <= 1; xOffset++)
            {
                ncX = cellX + xOffset;
                ncY = cellY + yOffset;

                if (ncX >= 0 && ncX < _colCells && ncY >= 0 && ncY < _rowCells)
                {
                    yield return _cells[ncY, ncX];
                }
            }
        }
    }

    public void Clear()
    {
        for (int row = 0; row < _rowCells; row++)
        {
            for (int col = 0; col < _colCells; col++)
            {
                _cells[row, col].Clear();
            }
        }

        _isEmpty = true;
    }

    public IEnumerator<SpatialHashCell> GetEnumerator()
    {
        for (int row = 0; row < _rowCells; row++)
        {
            for (int col = 0; col < _colCells; col++)
            {
                yield return _cells[row, col];
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private void ValidateCellIndex(int cellX, int cellY)
    {
        if (cellX < 0 || cellX >= _colCells || cellY < 0 || cellY >= _rowCells)
        {
            throw new IndexOutOfRangeException("Indices are out of bounds.");
        }
    }
}
