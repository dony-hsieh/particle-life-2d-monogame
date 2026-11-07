using ParticleLife2D.Core.Application.SnapshotTools.Results;
using ParticleLife2D.Core.FileIO;
using ParticleLife2D.Core.FileIO.FileModels;
using ParticleLife2D.Core.FileIO.Results;
using System.Collections.Generic;

namespace ParticleLife2D.Core.Application;

public class SnapshotIOState : ISnapshotIOState
{
    private readonly SnapshotZipLister _snapshotZipLister;
    private readonly SnapshotZipPreview _snapshotZipPreview;

    public IReadOnlyList<SnapshotZipFileInfo> FileInfos => _snapshotZipLister.FileInfos;
    public FileIOError? ListingError => _snapshotZipLister.Error;
    public int ListingWorkUpdatedId => _snapshotZipLister.LatestUpdatedId;

    public ManifestJson? Preview => _snapshotZipPreview.Preview;
    public FileIOError? PreviewError => _snapshotZipPreview.Error;
    public int PreviewWorkUpdatedId => _snapshotZipPreview.LatestUpdatedId;

    public SnapshotIOWorkStatus LoadingWorkStatus { get; set; }
    public FileIOError? LoadingError { get; set; }
    public IReadOnlyList<SnapshotValidationError>? ValidationErrors { get; set; }

    public SnapshotIOWorkStatus SavingWorkStatus { get; set; }
    public FileIOError? SavingError { get; set; }

    public SnapshotIOState(SnapshotZipLister snapshotZipLister, SnapshotZipPreview snapshotZipPreview)
    {
        _snapshotZipLister = snapshotZipLister;
        _snapshotZipPreview = snapshotZipPreview;

        LoadingWorkStatus = SnapshotIOWorkStatus.Idle;
        SavingWorkStatus = SnapshotIOWorkStatus.Idle;

        LoadingError = null;
        SavingError = null;
        ValidationErrors = null;
    }

    public void ResetLoadingWorkState(SnapshotIOWorkStatus loadingWorkStatus = SnapshotIOWorkStatus.Idle)
    {
        LoadingWorkStatus = loadingWorkStatus;
        LoadingError = null;
        ValidationErrors = null;
    }

    public void ResetSavingWorkState(SnapshotIOWorkStatus savingWorkStatus = SnapshotIOWorkStatus.Idle)
    {
        SavingWorkStatus = savingWorkStatus;
        SavingError = null;
    }
}
