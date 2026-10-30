using ParticleLife2D.Core.FileIO.Events;
using ParticleLife2D.Core.FileIO.FileModels;
using ParticleLife2D.Core.FileIO.Results;
using System;
using System.Collections.Generic;

namespace ParticleLife2D.Core.FileIO;

public class SnapshotIOCoordinator
{
    private readonly SnapshotZipFileTool _snapshotZipFileTool;
    private readonly SnapshotZipPreview _snapshotZipPreview;
    private readonly SnapshotZipLister _snapshotZipLister;

    private TaskWrapper<FileIOResult<SnapshotZip?>> _loadingTaskWrapper;
    private TaskWrapper<FileIOResult> _savingTaskWrapper;

    /// <summary>
    /// This event is triggered when a snapshot file has just been loaded.
    /// </summary>
    /// <remarks>
    /// You can get the loaded snapshot file object from the event argument.
    /// </remarks>
    public event EventHandler<SnapshotZipLoadedEventArgs>? SnapshotZipLoaded;

    /// <summary>
    /// This event is triggered when a snapshot file has just been saved completed.
    /// </summary>
    /// <remarks>
    /// You can get the result of saving task from the event argument.
    /// </remarks>
    public event EventHandler<SnapshotZipSavedEventArgs>? SnapshotZipSaved;

    public bool CanLoadNextSnapshot => _loadingTaskWrapper.IsNextTaskAvailable;
    public bool CanSaveNextSnapshot => _savingTaskWrapper.IsNextTaskAvailable;
    public IReadOnlyList<SnapshotZipFileInfo> SnapshotFileInfos => _snapshotZipLister.FileInfos;
    public ManifestJson? SnapshotPreview => _snapshotZipPreview.Preview;

    public SnapshotIOCoordinator(SnapshotZipFileTool snapshotZipFileTool,
                                 SnapshotZipPreview snapshotZipPreview,
                                 SnapshotZipLister snapshotZipLister)
    {
        _snapshotZipFileTool = snapshotZipFileTool;
        _snapshotZipPreview = snapshotZipPreview;
        _snapshotZipLister = snapshotZipLister;

        _loadingTaskWrapper = new TaskWrapper<FileIOResult<SnapshotZip?>>();
        _savingTaskWrapper = new TaskWrapper<FileIOResult>();
    }

    /// <summary>
    /// Request to load a snapshot file.
    /// </summary>
    /// <param name="filepath">The filepath of the snapshot file.</param>
    public void RequestLoadingSnapshot(string filepath)
    {
        _loadingTaskWrapper.Begin(async (token) => await _snapshotZipFileTool.LoadAsync(filepath));
    }

    /// <summary>
    /// Request to save a snapshot file.
    /// </summary>
    /// <param name="snapshotZip">The file object.</param>
    /// <param name="filepath">The filepath where the snapshot file will be saved.</param>
    public void RequestSavingSnapshot(SnapshotZip snapshotZip, string filepath)
    {
        _savingTaskWrapper.Begin(async (token) => await _snapshotZipFileTool.SaveAsync(snapshotZip, filepath));
    }

    /// <summary>
    /// Request to scan all snapshot files from given directory.
    /// </summary>
    /// <param name="directoryPath">The directory path that contains snapshot files.</param>
    public void RequestListingSnapshotFiles(string directoryPath)
    {
        _snapshotZipLister.RequestListingFiles(directoryPath);
    }

    /// <summary>
    /// Request to load the specified snapshot file preview.
    /// </summary>
    /// <param name="filepath">The filepath of the snapshot file.</param>
    public void RequestLoadingPreview(string filepath)
    {
        _snapshotZipPreview.RequestPreview(filepath);
    }

    public void Update()
    {
        if (_loadingTaskWrapper.Update())
        {
            SnapshotZipLoaded?.Invoke(this, new SnapshotZipLoadedEventArgs()
            {
                IsTaskCompletedSuccessfully = _loadingTaskWrapper.IsTaskCompletedSuccessfully,
                Result = _loadingTaskWrapper.Result
            });
            _loadingTaskWrapper.ClearResult();
        }

        if (_savingTaskWrapper.Update())
        {
            SnapshotZipSaved?.Invoke(this, new SnapshotZipSavedEventArgs()
            {
                IsTaskCompletedSuccessfully = _savingTaskWrapper.IsTaskCompletedSuccessfully,
                Result = _savingTaskWrapper.Result
            });
            _savingTaskWrapper.ClearResult();
        }

        _snapshotZipLister.Update();

        _snapshotZipPreview.Update();
    }
}
