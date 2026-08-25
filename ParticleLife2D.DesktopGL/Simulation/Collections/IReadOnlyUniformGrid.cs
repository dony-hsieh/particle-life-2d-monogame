using System;

namespace ParticleLife2D.DesktopGL.Simulation.Collections;

public interface IReadOnlyUniformGrid
{
    public int CellCount { get; }
    public int YCellCount { get; }
    public int XCellCount { get; }
    public float CellSize { get; }

    public ReadOnlySpan<int> GetParticleIndices(int cellIndex);

    /// <summary>
    /// Get the neighboring cells (3x3 range) of the specific cell.
    /// </summary>
    /// <param name="cellIndex">Center cell of the 3x3 range.</param>
    /// <returns>
    /// The indices of the neighboring cells.
    /// </returns>
    /// <exception cref="ArgumentException"></exception>
    public ReadOnlySpan<int> GetNeighboringCells(int cellIndex, bool wrappedBoundary);

    public int GetParticleCountOfCell(int cellIndex);
}
