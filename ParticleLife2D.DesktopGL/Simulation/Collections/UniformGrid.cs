using ParticleLife2D.DesktopGL.Simulation.Types;
using System;
using System.Collections.Generic;

namespace ParticleLife2D.DesktopGL.Simulation.Collections;

public class UniformGrid
{
    private float _cellSize;
    private int _yCellCount;
    private int _xCellCount;
    private int _particleCount;

    private int[] _particleIndices;  // 儲存所有粒子的索引 (照所屬 cell index 順序排序)
    private int[] _cellParticleCounts;  // 儲存每個網格包含的粒子數量
    private int[] _cellBeginIndices;  // 儲存每個網格在 _particleIndices 中的區段起始索引
    private int[] _cellIndices;  // 暫存所有粒子的對應網格索引 (_cellIndices[i] = cellIndex of particles[i])
    private int[] _insertionIndices;  // 暫存每個網格的插入索引，用來將粒子放到所屬網格在 _particleIndices 中劃分的區間

    private int[] _neighborIndicies;  // 儲存所有網格的相鄰 3x3 區域的網格索引
    private int[] _cellNeighborCounts;  // 儲存每個網格的相鄰 3x3 區域的網格數量
    private int[] _neighborBeginIndices;  // 儲存每個網格在 _neighborIndicies 中的區段起始索引

    /// <summary>
    /// The number of cells in the UniformGrid.
    /// </summary>
    public int CellCount => _yCellCount * _xCellCount;

    public int YCellCount => _yCellCount;
    public int XCellCount => _xCellCount;
    public float CellSize => _cellSize;

    public UniformGrid(int spaceWidth, int spaceHeight, float cellSize, int particleCount)
    {
        if (spaceWidth <= 0 || spaceHeight <= 0 || cellSize <= 0 || particleCount <= 0)
        {
            throw new ArgumentException("Arguments of UniformGrid cannot be zero or negative");
        }

        _cellSize = cellSize;
        _yCellCount = (int)Math.Ceiling(spaceHeight / _cellSize);
        _xCellCount = (int)Math.Ceiling(spaceWidth / _cellSize);
        _particleCount = 0;

        _particleIndices = new int[particleCount];
        _cellIndices = new int[particleCount];
        _cellParticleCounts = new int[CellCount];
        _insertionIndices = new int[CellCount];
        _cellBeginIndices = new int[CellCount];

        _neighborIndicies = new int[ComputeNeighborIndiciesCapacity()];
        _cellNeighborCounts = new int[CellCount];
        _neighborBeginIndices = new int[CellCount];

        FindNeighbors();
    }

    public void Partition(IEnumerable<Particle> particles, int particleCount)
    {
        // Predict capacity by given particleCount
        EnsureSufficientCapacity(particleCount);
        _particleCount = 0;

        int particleIndex = -1;
        int cx, cy, cellIndex, insertionIndex;

        // Reset _cellCounts
        for (int i = 0; i < CellCount; i++)
        {
            _cellParticleCounts[i] = 0;
        }

        // Compute the cell of every particle
        foreach (Particle p in particles)
        {
            particleIndex++;
            cx = (int)Math.Floor(p.Position.X / _cellSize);
            cy = (int)Math.Floor(p.Position.Y / _cellSize);

            if (cx >= 0 && cx < _xCellCount && cy >= 0 && cy < _yCellCount)
            {
                cellIndex = cy * _xCellCount + cx;
                _cellIndices[particleIndex] = cellIndex;  // Save the cell of particle
                _cellParticleCounts[cellIndex]++;  // Accumulate the number of particles in the cell
                _particleCount++;  // Accumulate real particle count
            }
        }

        // Compute the cell_insertion_index of every cell
        insertionIndex = 0;
        for (cellIndex = 0; cellIndex < CellCount; cellIndex++)
        {
            _insertionIndices[cellIndex] = insertionIndex;  // The start index of the cell
            _cellBeginIndices[cellIndex] = insertionIndex;  // The start index of the cell
            insertionIndex += _cellParticleCounts[cellIndex];  // Move insertion_index forward by cell_count
        }

        // Put every particle index into the segment of the cell in _particleIndices
        for (particleIndex = 0; particleIndex < _particleCount; particleIndex++)
        {
            cellIndex = _cellIndices[particleIndex];
            _particleIndices[_insertionIndices[cellIndex]] = particleIndex;
            _insertionIndices[cellIndex]++;
        }
    }

    public ReadOnlySpan<int> GetParticleIndices(int cellIndex)
    {
        if (cellIndex < 0 || cellIndex >= CellCount)
        {
            throw new ArgumentException("The cellIndex is out of bound.");
        }

        return _particleIndices.AsSpan(_cellBeginIndices[cellIndex], _cellParticleCounts[cellIndex]);
    }

    public ReadOnlySpan<int> GetNeighboringCells(int cellIndex)
    {
        if (cellIndex < 0 || cellIndex >= CellCount)
        {
            throw new ArgumentException("The cellIndex is out of bound.");
        }

        return _neighborIndicies.AsSpan(_neighborBeginIndices[cellIndex], _cellNeighborCounts[cellIndex]);
    }

    public int GetParticleCountOfCell(int cellIndex)
    {
        if (cellIndex < 0 || cellIndex >= CellCount)
        {
            return 0;
        }

        return _cellParticleCounts[cellIndex];
    }

    private void EnsureSufficientCapacity(int particleCount)
    {
        if (particleCount > _particleIndices.Length)
        {
            int capacity = _particleIndices.Length * 2;
            _particleIndices = new int[capacity];
            _cellIndices = new int[capacity];
        }
    }

    private int ComputeNeighborIndiciesCapacity()
    {
        /**
         * The total number of neighboring cells of all cells is the sum of the following terms :
         *   Corner cell = 16
         *   Edge cell(excluding corners) = 12 * (_xCellCount + _yCellCount - 4)
         *   Center cell = 9 * (_xCellCount - 2) * (_yCellCount - 2)
         */
        return 16 + 12 * (_xCellCount + _yCellCount - 4) + 9 * (_xCellCount - 2) * (_yCellCount - 2);
    }

    private void FindNeighbors()
    {
        int cellIndex, x, y, i;
        int cx, cy, xOffset, yOffset;
        int insertionIndex = 0;
        List<int> neighbors = new(9);

        for (cellIndex = 0; cellIndex < CellCount; cellIndex++)
        {
            y = cellIndex / _xCellCount;
            x = cellIndex % _xCellCount;

            for (yOffset = -1; yOffset <= 1; yOffset++)
            {
                for (xOffset = -1; xOffset <= 1; xOffset++)
                {
                    cy = y + yOffset;
                    cx = x + xOffset;

                    if (cy >= 0 && cy < _yCellCount && cx >= 0 && cx < _xCellCount)
                    {
                        neighbors.Add(cy * _xCellCount + cx);
                    }
                }
            }

            _cellNeighborCounts[cellIndex] = neighbors.Count;
            _neighborBeginIndices[cellIndex] = insertionIndex;
            for (i = 0; i < neighbors.Count; i++)
            {
                _neighborIndicies[insertionIndex] = neighbors[i];
                insertionIndex++;
            }

            neighbors.Clear();
        }
    }
}
