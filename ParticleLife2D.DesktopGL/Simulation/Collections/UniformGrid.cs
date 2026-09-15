using ParticleLife2D.DesktopGL.Simulation.Types;
using System;
using System.Collections.Generic;

namespace ParticleLife2D.DesktopGL.Simulation.Collections;

public class UniformGrid : IReadOnlyUniformGrid
{
    private float _spaceWidth;
    private float _spaceHeight;
    private float _cellSize;
    private int _yCellCount;
    private int _xCellCount;

    private int[] _particleIndices;  // 儲存所有粒子的索引 (照所屬 cell index 順序排序)
    private int[] _cellParticleCounts;  // 儲存每個網格包含的粒子數量

    private int[] _cellBeginIndices;  // 儲存每個網格在 _particleIndices 中的區段起始索引
    private int[] _cellIndices;  // 暫存所有粒子的對應網格索引 (_cellIndices[i] = cellIndex of particles[i])
    private int[] _insertionIndices;  // 暫存每個網格的插入索引，用來將粒子放到所屬網格在 _particleIndices 中劃分的區間

    private int[] _neighborIndicies;  // 儲存所有網格的相鄰 3x3 區域的網格索引
    private int[] _cellNeighborCounts;  // 儲存每個網格的相鄰 3x3 區域的網格數量 (不計入 WrappedBoundary 模式的循環邊界)
    private int[] _neighborBeginIndices;  // 儲存每個網格在 _neighborIndicies 中的區段起始索引

    public int CellCount => _yCellCount * _xCellCount;
    public int YCellCount => _yCellCount;
    public int XCellCount => _xCellCount;
    public float CellSize => _cellSize;

    public UniformGrid(int spaceWidth, int spaceHeight, float cellSize, int particleCount)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(spaceWidth, 0);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(spaceHeight, 0);
        ArgumentOutOfRangeException.ThrowIfLessThan(cellSize, 1.0f);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(particleCount, 0);

        _cellSize = cellSize;
        _spaceWidth = spaceWidth;
        _spaceHeight = spaceHeight;

        // ====== 與粒子數量相關的容器 ======
        _particleIndices = new int[particleCount];
        _cellIndices = new int[particleCount];

        // ====== 與網格數量相關的容器 ======
        _yCellCount = (int)Math.Ceiling(spaceHeight / _cellSize);
        _xCellCount = (int)Math.Ceiling(spaceWidth / _cellSize);

        _cellParticleCounts = new int[CellCount];
        _cellBeginIndices = new int[CellCount];
        _insertionIndices = new int[CellCount];

        // 相鄰網格的固定查找表
        _neighborIndicies = new int[9 * CellCount];
        _cellNeighborCounts = new int[CellCount];
        _neighborBeginIndices = new int[CellCount];

        FindNeighbors();
    }

    public void Partition(IReadOnlyList<Particle> particles)
    {
        // Predict capacity by given particleCount
        EnsureSufficientCapacity(particles.Count);

        int cx, cy, particleIndex, cellIndex, insertionIndex;
        Particle p;

        // Reset _cellCounts
        for (int i = 0; i < CellCount; i++)
        {
            _cellParticleCounts[i] = 0;
        }

        // Compute the cell index of every particle
        for (particleIndex = 0; particleIndex < particles.Count; particleIndex++)
        {
            p = particles[particleIndex];
            cx = (int)Math.Floor(p.Position.X / _cellSize);
            cy = (int)Math.Floor(p.Position.Y / _cellSize);

            if (cx >= 0 && cx < _xCellCount && cy >= 0 && cy < _yCellCount)
            {
                cellIndex = cy * _xCellCount + cx;
                _cellIndices[particleIndex] = cellIndex;  // Save the cell of particle
                _cellParticleCounts[cellIndex]++;  // Accumulate the number of particles in the cell
            }
            else
            {
                // The particle is out of uniform grid
                _cellIndices[particleIndex] = -1;
            }
        }

        // Compute the cell_insertion_index of every cell
        insertionIndex = 0;
        for (cellIndex = 0; cellIndex < CellCount; cellIndex++)
        {
            _insertionIndices[cellIndex] = insertionIndex;  // The start index of the cell
            _cellBeginIndices[cellIndex] = insertionIndex;  // The start index of the cell (readonly)
            insertionIndex += _cellParticleCounts[cellIndex];  // Move insertion_index forward by cell_count
        }

        // Put every particle index into the segment of the cell in _particleIndices
        for (particleIndex = 0; particleIndex < particles.Count; particleIndex++)
        {
            cellIndex = _cellIndices[particleIndex];
            if (cellIndex == -1) { continue; }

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

    /// <summary>
    /// Get the neighboring cells (3x3 range) of the specific cell.
    /// </summary>
    /// <param name="cellIndex">Center cell of the 3x3 range.</param>
    /// <returns>
    /// The indices of the neighboring cells.
    /// </returns>
    /// <exception cref="ArgumentException"></exception>
    public ReadOnlySpan<int> GetNeighboringCells(int cellIndex, bool wrappedBoundary)
    {
        if (cellIndex < 0 || cellIndex >= CellCount)
        {
            throw new ArgumentException("The cellIndex is out of bound.");
        }

        if (wrappedBoundary)
        {
            // 循環邊界模式下的相鄰網格數量固定為 9
            return _neighborIndicies.AsSpan(_neighborBeginIndices[cellIndex], 9);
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

    /// <summary>
    /// Get the neighboring cells [(2L+1)x(2L+1) range] of the specific cell.
    /// </summary>
    /// <param name="cellIndex">The index of the center cell.</param>
    /// <param name="layer">The search range for neighboring cells. This value cannot be less than 1.</param>
    /// <param name="container">An integer list that is used to store the indices of extended neighboring cells,</param>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public void GetExtendedNeighboringCells(int cellIndex, int layer, List<int> container)
    {
        if (cellIndex < 0 || cellIndex >= CellCount)
        {
            throw new ArgumentException("The cellIndex is out of bound.");
        }
        ArgumentOutOfRangeException.ThrowIfLessThan(layer, 1);

        int y = cellIndex / _xCellCount;
        int x = cellIndex % _xCellCount;
        int cy, cx;

        container.Clear();

        for (int yOffset = -layer; yOffset <= layer; yOffset++)
        {
            for (int xOffset = -layer; xOffset <= layer; xOffset++)
            {
                cy = y + yOffset;
                cx = x + xOffset;

                if (cy >= 0 && cy < _yCellCount && cx >= 0 && cx < _xCellCount)
                {
                    container.Add(cy * _xCellCount + cx);
                }
            }
        }
    }

    public int GetCellBySpacePosition(float x, float y)
    {
        int cx = (int)Math.Floor(x / _cellSize);
        int cy = (int)Math.Floor(y / _cellSize);

        if (cx >= 0 && cx < _xCellCount && cy >= 0 && cy < _yCellCount)
        {
            return cy * _xCellCount + cx;
        }

        return -1;
    }

    public bool GetCellsWithCircleRange(float x, float y, float radius, List<int> container)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(radius, 1.0f);

        // Find which cell the given position in
        int centerCellIndex = GetCellBySpacePosition(x, y);
        if (centerCellIndex == -1) { return false; }

        // Get cells which are in the circle range with given radius
        int searchLayer = (int)Math.Ceiling(radius / _cellSize);
        GetExtendedNeighboringCells(centerCellIndex, searchLayer, container);

        return true;
    }

    public void SetCellSize(float cellSize)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(cellSize, 1.0f);

        int newYCellCount = (int)Math.Ceiling(_spaceHeight / cellSize);
        int newXCellCount = (int)Math.Ceiling(_spaceWidth / cellSize);

        // Rebuild grid-related structures when CellCount changed
        if (newYCellCount != _yCellCount || newXCellCount != _xCellCount)
        {
            _yCellCount = newYCellCount;
            _xCellCount = newXCellCount;

            _cellParticleCounts = new int[CellCount];
            _cellBeginIndices = new int[CellCount];
            _insertionIndices = new int[CellCount];

            _neighborIndicies = new int[9 * CellCount];
            _cellNeighborCounts = new int[CellCount];
            _neighborBeginIndices = new int[CellCount];

            FindNeighbors();
        }

        _cellSize = cellSize;
    }

    private void EnsureSufficientCapacity(int particleCount)
    {
        if (particleCount <= _particleIndices.Length) { return; }

        int capacity = 2 * _particleIndices.Length;
        while (particleCount > capacity) { capacity *= 2; }

        _particleIndices = new int[capacity];
        _cellIndices = new int[capacity];
    }

    private void FindNeighbors()
    {
        int cellIndex, x, y, cx, cy, xOffset, yOffset;
        int insertionIndex = 0;
        bool isWrappedNeighbor;
        List<int> wrappedNeighbors = new(9);

        for (cellIndex = 0; cellIndex < CellCount; cellIndex++)
        {
            // Reset counter and set begin index
            _cellNeighborCounts[cellIndex] = 0;
            _neighborBeginIndices[cellIndex] = insertionIndex;
            wrappedNeighbors.Clear();

            // 2D-index of cellIndex
            y = cellIndex / _xCellCount;
            x = cellIndex % _xCellCount;

            // Find neighboring cells
            for (yOffset = -1; yOffset <= 1; yOffset++)
            {
                for (xOffset = -1; xOffset <= 1; xOffset++)
                {
                    // 2D-index of neighboring cell
                    cy = y + yOffset;
                    cx = x + xOffset;
                    isWrappedNeighbor = false;

                    // Check edge conditions
                    if (cy < 0)
                    {
                        cy += _yCellCount;
                        isWrappedNeighbor = true;
                    }
                    else if (cy >= _yCellCount)
                    {
                        cy -= _yCellCount;
                        isWrappedNeighbor = true;
                    }
                    if (cx < 0)
                    {
                        cx += _xCellCount;
                        isWrappedNeighbor = true;
                    }
                    else if (cx >= _xCellCount)
                    {
                        cx -= _xCellCount;
                        isWrappedNeighbor = true;
                    }

                    // 1. 在 2D 索引座標上明確相鄰的 cell 直接加入 _neighborIndicies。
                    // 2. 在循環邊界模式下被視為循環相鄰的 cell 先加入 wrappedNeighbors，再一併加入 _neighborIndicies。
                    //    wrappedNeighbors 的數量不被計入 _cellNeighborCounts，因為在循環模式下相鄰 cell 的數量固定為 9。
                    if (!isWrappedNeighbor)
                    {
                        // 明確相鄰
                        _neighborIndicies[insertionIndex] = cy * _xCellCount + cx;
                        _cellNeighborCounts[cellIndex]++;
                        insertionIndex++;
                    }
                    else
                    {
                        // 循環相鄰
                        wrappedNeighbors.Add(cy * _xCellCount + cx);
                    }
                }
            }

            // Handle wrappedNeighbors
            foreach (int nbrCellIndex in wrappedNeighbors)
            {
                _neighborIndicies[insertionIndex] = nbrCellIndex;
                insertionIndex++;
            }
        }
    }
}
