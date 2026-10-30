using ParticleLife2D.Core.FileIO.FileModels;
using ParticleLife2D.Core.FileIO.Results;
using System;

namespace ParticleLife2D.Core.FileIO.Events;

public class SnapshotZipLoadedEventArgs : EventArgs
{
    public required bool IsTaskCompletedSuccessfully { get; set; }
    public required FileIOResult<SnapshotZip?> Result { get; set; }
}
