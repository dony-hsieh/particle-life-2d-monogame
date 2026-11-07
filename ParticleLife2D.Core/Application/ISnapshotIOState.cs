using ParticleLife2D.Core.Application.SnapshotTools.Results;
using ParticleLife2D.Core.FileIO.FileModels;
using ParticleLife2D.Core.FileIO.Results;
using System.Collections.Generic;

namespace ParticleLife2D.Core.Application;

public enum SnapshotIOWorkStatus
{
    Idle,
    Running,
    Succeeded,
    Failed
}

public interface ISnapshotIOState
{
    public IReadOnlyList<SnapshotZipFileInfo> FileInfos { get; }
    public FileIOError? ListingError { get; }
    public int ListingWorkUpdatedId { get; }

    public ManifestJson? Preview { get; }
    public FileIOError? PreviewError { get; }
    public int PreviewWorkUpdatedId { get; }

    public SnapshotIOWorkStatus SavingWorkStatus { get; }
    public FileIOError? SavingError { get; }

    public SnapshotIOWorkStatus LoadingWorkStatus { get; }
    public FileIOError? LoadingError { get; }
    public IReadOnlyList<SnapshotValidationError>? ValidationErrors { get; }
}
