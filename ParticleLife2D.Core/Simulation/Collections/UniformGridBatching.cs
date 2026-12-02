using System;
using System.Collections.Generic;

namespace ParticleLife2D.Core.Simulation.Collections;

public class UniformGridBatching : IReadOnlyUniformGridBatching
{
    private int _batchCount;

    /// <summary>按照 Batch Index 順序儲存每個 Batch 包含的 Cell 的索引。(陣列長度等於 CellCount)</summary>
    private int[] _cellIndices;
    /// <summary>儲存每個 Batch 在 _cellIndices 陣列中的區段起始索引。</summary>
    private int[] _batchBeginIndices;
    /// <summary>儲存每個 Batch 包含的 Cell 數量，相當於每個 Batch 在 _cellIndices 陣列中的區段長度。</summary>
    private int[] _batchSizes;

    private List<int> _batchBuffer;

    public int BatchCount => _batchCount;

    public UniformGridBatching(int initCellCount, int initBatchBufferSize)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(initCellCount, 0);
        ArgumentOutOfRangeException.ThrowIfLessThan(initBatchBufferSize, 0);

        _batchCount = 0;

        _cellIndices = new int[initCellCount];
        _batchBeginIndices = new int[initCellCount];
        _batchSizes = new int[initCellCount];

        _batchBuffer = new List<int>(initBatchBufferSize);
    }

    public void CreateBatches(IReadOnlyUniformGrid uniformGrid,
                              int maxBatchSize,
                              int maxBatchWorkload,
                              float heavyWorkloadRatio = 0.8f)
    {
        EnsureSufficientCapacity(uniformGrid.CellCount);
        _batchCount = 0;
        _batchBuffer.Clear();

        ReadOnlySpan<int> cellParticleCounts = uniformGrid.GetCellParticleCounts();
        int heavyWorkload = (int)(maxBatchWorkload * heavyWorkloadRatio);
        int batchBeginIndex = 0, batchSize = 0, batchWorkload = 0, workload;

        for (int cellIndex = 0; cellIndex < cellParticleCounts.Length; cellIndex++)
        {
            workload = cellParticleCounts[cellIndex];

            // Check if the workloads of the current cell are too heavy
            if (workload >= heavyWorkload)
            {
                // Pack this cell index into a new single batch (not the open batch)
                PackHeavyBatch(cellIndex, batchBeginIndex);

                // Remember to move the open batch's BeginIndex forward by one after PackHeavyBatch() method
                batchBeginIndex++;
                continue;
            }

            // Check if the current open batch is full, or will be full
            if (batchSize >= maxBatchSize || batchWorkload + workload > maxBatchWorkload)
            {
                // Pack the current open batch
                PackOpenBatch(batchBeginIndex, batchSize);

                // Create a new open batch
                _batchBuffer.Clear();
                batchBeginIndex += batchSize;
                batchSize = 0;
                batchWorkload = 0;
            }

            // Put the current cell index into the current open batch
            _batchBuffer.Add(cellIndex);
            batchSize++;
            batchWorkload += workload;
        }

        // Pack the last open batch
        if (batchSize > 0)
        {
            PackOpenBatch(batchBeginIndex, batchSize);
        }
    }

    /// <summary>
    /// Gets the cell indices of the specific batch.
    /// </summary>
    public ReadOnlySpan<int> GetCellIndices(int batchIndex)
    {
        if (batchIndex < 0 || batchIndex >= _batchCount)
        {
            throw new ArgumentException("The batchIndex is out of bound.");
        }

        return _cellIndices.AsSpan(_batchBeginIndices[batchIndex], _batchSizes[batchIndex]);
    }

    private void PackOpenBatch(int batchBeginIndex, int batchSize)
    {
        _batchBuffer.CopyTo(0, _cellIndices, batchBeginIndex, batchSize);
        _batchBeginIndices[_batchCount] = batchBeginIndex;
        _batchSizes[_batchCount] = batchSize;
        _batchCount++;
    }

    private void PackHeavyBatch(int cellIndex, int batchBeginIndex)
    {
        _cellIndices[batchBeginIndex] = cellIndex;
        _batchBeginIndices[_batchCount] = batchBeginIndex;
        _batchSizes[_batchCount] = 1;
        _batchCount++;
    }

    private void EnsureSufficientCapacity(int cellCount)
    {
        if (cellCount <= _cellIndices.Length)
        {
            return;
        }

        int capacity = 2 * _cellIndices.Length;
        while (capacity < cellCount) { capacity *= 2; }

        _cellIndices = new int[capacity];
        _batchBeginIndices = new int[capacity];
        _batchSizes = new int[capacity];
    }
}
