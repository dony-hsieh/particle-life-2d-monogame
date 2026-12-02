using System;
using System.Collections.Generic;

namespace ParticleLife2D.Core.Simulation.Collections;

public interface IReadOnlyUniformGrid
{
    public int CellCount { get; }
    public int YCellCount { get; }
    public int XCellCount { get; }
    public float CellSize { get; }
    public int MaxCellParticleCount { get; }

    /// <summary>
    /// Gets the number of particles of all cells.
    /// </summary>
    public ReadOnlySpan<int> GetCellParticleCounts();

    /// <summary>
    /// Gets the number of particles of the specific cell.
    /// </summary>
    public int GetCellParticleCount(int cellIndex);

    /// <summary>
    /// Gets the particle indices of the specific cell.
    /// </summary>
    public ReadOnlySpan<int> GetParticleIndices(int cellIndex);

    /// <summary>
    /// Gets the 3x3 cell area centered around the specific cell.
    /// </summary>
    /// <returns>
    /// The cell indices in the 3x3 cell area.
    /// </returns>
    public ReadOnlySpan<int> GetNeighboringCells(int cellIndex, bool wrappedBoundary);

    /// <summary>
    /// Gets the <b>(2L+1)x(2L+1)</b> cell area centered around the specific cell.<br/>
    /// </summary>
    /// <param name="cellIndex">The index of the center cell.</param>
    /// <param name="layer">The search range for neighboring cells. This value cannot be less than 1.</param>
    /// <param name="container">An integer list used to store the indices of the cell area.</param>
    public void GetExtendedNeighboringCells(int cellIndex, int layer, List<int> container);

    /// <summary>
    /// Gets the cell area which can cover the given circular range.
    /// </summary>
    /// <param name="x">The x-coordinate of the center of the circle.</param>
    /// <param name="y">The y-coordinate of the center of the circle.</param>
    /// <param name="radius">The radius of the circle.</param>
    /// <param name="container">An integer list used to store the indices of the cell area.</param>
    /// <returns>True if the position of the circle is in the range of the uniform grid. Otherwise false.</returns>
    public bool GetCellsWithCircleRange(float x, float y, float radius, List<int> container);
}
