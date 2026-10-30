using ParticleLife2D.Core.FileIO.Results;
using System;

namespace ParticleLife2D.Core.FileIO.Events;

public class SnapshotZipSavedEventArgs : EventArgs
{
    public required bool IsTaskCompletedSuccessfully { get; set; }
    public required FileIOResult Result { get; set; }
}
