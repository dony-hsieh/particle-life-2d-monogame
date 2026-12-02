using ParticleLife2D.Core.Simulation.Types;
using System;
using System.Collections.Generic;

namespace ParticleLife2D.Core.Simulation.Collections;

public class UniformGrid : IReadOnlyUniformGrid
{
    private float _spaceWidth;
    private float _spaceHeight;
    private float _cellSize;
    private int _yCellCount;
    private int _xCellCount;
    private int _maxCellParticleCount;

    /// <summary>按照 Cell Index 順序儲存每個 Cell 包含的粒子的索引。</summary>
    private int[] _particleIndices;
    /// <summary>儲存每個 Cell 包含的粒子數量，相當於每個 Cell 在 _particleIndices 陣列中的區段長度。</summary>
    private int[] _cellParticleCounts;
    /// <summary>儲存每個 Cell 在 _particleIndices 中的區段起始索引。</summary>
    private int[] _cellBeginIndices;

    /// <summary>暫存所有粒子的對應網格索引。</summary>
    /// <remarks>_particleCellIndices[i] = The cell index of particles[i]</remarks>
    private int[] _particleCellIndices;
    /// <summary>暫存每個網格的插入索引，用來將粒子放到所屬 Cell 在 _particleIndices 陣列中劃分的區間。</summary>
    private int[] _insertionIndices;

    /// <summary>儲存所有 Cell 以自身為中心相鄰 3x3 區域的 Cell Index。</summary>
    /// <remarks>
    /// 每個 Cell 的區段長度固定為 <b>N + M = 9</b>，其中前 N 個元素為直接相鄰的 Cell Indices，後 M 個元素為循環相鄰的 Cell Indices。<br/>
    /// 數值 N 會被直接儲存在 _cellNeighborCounts 陣列中。
    /// </remarks>
    private int[] _neighborIndicies;
    /// <summary>儲存每個 Cell 以自身為中心直接相鄰 3x3 區域的 Cell 數量 (不計入 WrappedBoundary 模式的循環邊界)。</summary>
    private int[] _cellNeighborCounts;
    /// <summary>儲存每個 Cell 在 _neighborIndicies 陣列中的區段起始索引。</summary>
    private int[] _neighborBeginIndices;

    public int CellCount => _yCellCount * _xCellCount;
    public int YCellCount => _yCellCount;
    public int XCellCount => _xCellCount;
    public float CellSize => _cellSize;
    public int MaxCellParticleCount => _maxCellParticleCount;

    public UniformGrid(int spaceWidth, int spaceHeight, float cellSize, int particleCount)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(spaceWidth, 0);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(spaceHeight, 0);
        ArgumentOutOfRangeException.ThrowIfLessThan(cellSize, 1.0f);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(particleCount, 0);

        _cellSize = cellSize;
        _spaceWidth = spaceWidth;
        _spaceHeight = spaceHeight;
        _yCellCount = (int)Math.Ceiling(spaceHeight / _cellSize);
        _xCellCount = (int)Math.Ceiling(spaceWidth / _cellSize);
        _maxCellParticleCount = 0;

        // ====== 與粒子數量相關的容器 ======
        _particleIndices = new int[particleCount];
        _particleCellIndices = new int[particleCount];

        // ====== 與網格數量相關的容器 ======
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

        // Reset the particle count of every cell
        for (int i = 0; i < CellCount; i++)
        {
            _cellParticleCounts[i] = 0;
        }
        _maxCellParticleCount = 0;

        // Compute the cell index of every particle
        for (particleIndex = 0; particleIndex < particles.Count; particleIndex++)
        {
            p = particles[particleIndex];
            cx = (int)Math.Floor(p.Position.X / _cellSize);
            cy = (int)Math.Floor(p.Position.Y / _cellSize);

            if (cx >= 0 && cx < _xCellCount && cy >= 0 && cy < _yCellCount)
            {
                cellIndex = cy * _xCellCount + cx;
                _particleCellIndices[particleIndex] = cellIndex;  // Save the cell index where the particle at
                _cellParticleCounts[cellIndex]++;  // Accumulate the number of particles in the cell
            }
            else
            {
                // The particle is out of uniform grid
                _particleCellIndices[particleIndex] = -1;
            }
        }

        // Compute the cell_insertion_index of every cell
        insertionIndex = 0;
        for (cellIndex = 0; cellIndex < CellCount; cellIndex++)
        {
            _insertionIndices[cellIndex] = insertionIndex;  // The start index of the cell
            _cellBeginIndices[cellIndex] = insertionIndex;  // The start index of the cell (readonly)
            insertionIndex += _cellParticleCounts[cellIndex];  // Move insertion_index forward by cell_count

            // Find the maximum particle count
            if (_cellParticleCounts[cellIndex] > _maxCellParticleCount)
            {
                _maxCellParticleCount = _cellParticleCounts[cellIndex];
            }
        }

        // Put every particle index into the segment of the cell in _particleIndices
        for (particleIndex = 0; particleIndex < particles.Count; particleIndex++)
        {
            cellIndex = _particleCellIndices[particleIndex];
            if (cellIndex == -1) { continue; }

            _particleIndices[_insertionIndices[cellIndex]] = particleIndex;
            _insertionIndices[cellIndex]++;
        }
    }

    /// <summary>
    /// Gets the number of particles of all cells.
    /// </summary>
    public ReadOnlySpan<int> GetCellParticleCounts()
    {
        return _cellParticleCounts.AsSpan();
    }

    /// <summary>
    /// Gets the number of particles of the specific cell.
    /// </summary>
    public int GetCellParticleCount(int cellIndex)
    {
        if (cellIndex < 0 || cellIndex >= CellCount)
        {
            return 0;
        }

        return _cellParticleCounts[cellIndex];
    }

    /// <summary>
    /// Gets the particle indices of the specific cell.
    /// </summary>
    public ReadOnlySpan<int> GetParticleIndices(int cellIndex)
    {
        if (cellIndex < 0 || cellIndex >= CellCount)
        {
            throw new ArgumentException("The cellIndex is out of bound.");
        }

        return _particleIndices.AsSpan(_cellBeginIndices[cellIndex], _cellParticleCounts[cellIndex]);
    }

    /// <summary>
    /// Gets the 3x3 cell area centered around the specific cell.
    /// </summary>
    /// <returns>
    /// The cell indices in the 3x3 cell area.
    /// </returns>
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

    /// <summary>
    /// Gets the <b>(2L+1)x(2L+1)</b> cell area centered around the specific cell.<br/>
    /// </summary>
    /// <param name="cellIndex">The index of the center cell.</param>
    /// <param name="layer">The search range for neighboring cells. This value cannot be less than 1.</param>
    /// <param name="container">An integer list used to store the indices of the cell area.</param>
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

    /// <summary>
    /// Gets the cell area which can cover the given circular range.
    /// </summary>
    /// <param name="x">The x-coordinate of the center of the circle.</param>
    /// <param name="y">The y-coordinate of the center of the circle.</param>
    /// <param name="radius">The radius of the circle.</param>
    /// <param name="container">An integer list used to store the indices of the cell area.</param>
    /// <returns>True if the position of the circle is in the range of the uniform grid. Otherwise false.</returns>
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

    private int GetCellBySpacePosition(float x, float y)
    {
        int cx = (int)Math.Floor(x / _cellSize);
        int cy = (int)Math.Floor(y / _cellSize);

        if (cx >= 0 && cx < _xCellCount && cy >= 0 && cy < _yCellCount)
        {
            return cy * _xCellCount + cx;
        }

        return -1;
    }

    private void EnsureSufficientCapacity(int particleCount)
    {
        if (particleCount <= _particleIndices.Length) { return; }

        int capacity = 2 * _particleIndices.Length;
        while (particleCount > capacity) { capacity *= 2; }

        _particleIndices = new int[capacity];
        _particleCellIndices = new int[capacity];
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
