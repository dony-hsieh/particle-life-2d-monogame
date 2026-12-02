using System;

namespace ParticleLife2D.Core.Simulation.Collections;

public interface IReadOnlyUniformGridBatching
{
    public int BatchCount { get; }

    public ReadOnlySpan<int> GetCellIndices(int batchIndex);
}
