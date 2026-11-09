using Microsoft.Extensions.Logging;
using ParticleLife2D.Core.FileIO.FileModels;
using ParticleLife2D.Core.FileIO.Results;
using System.Diagnostics.CodeAnalysis;

namespace ParticleLife2D.Core.FileIO;

public class SnapshotZipSaver
{
    private readonly SnapshotZipFileTool _snapshotZipFileTool;
    private readonly ILogger<SnapshotZipSaver> _logger;

    private TaskWrapper<FileIOResult> _savingTaskWrapper;
    private FileIOResult? _pendingResult;

    public bool CanSaveNextSnapshot => _pendingResult is null && _savingTaskWrapper.IsNextTaskAvailable;

    public SnapshotZipSaver(SnapshotZipFileTool snapshotZipFileTool, ILogger<SnapshotZipSaver> logger)
    {
        _snapshotZipFileTool = snapshotZipFileTool;
        _logger = logger;

        _savingTaskWrapper = new TaskWrapper<FileIOResult>();
        _pendingResult = null;
    }

    /// <summary>Request to save a snapshot file.</summary>
    /// <param name="snapshotZip">The file object.</param>
    /// <param name="filepath">The filepath where the snapshot file will be saved.</param>
    /// <returns>
    /// True if a new saving work is activated successfully. Otherwise false.
    /// </returns>
    public bool RequestSaving(SnapshotZip snapshotZip, string filepath)
    {
        if (_pendingResult is not null)
        {
            return false;
        }

        return _savingTaskWrapper.Begin(
            async (token) => await _snapshotZipFileTool.SaveAsync(snapshotZip, filepath));
    }

    /// <summary>
    /// Try to consume the result of work.
    /// </summary>
    /// <remarks>
    /// The newer request behaviors will be disabled until you explicitly consume the result.
    /// </remarks>
    /// <returns>True if the result is definitely consumed. Otherwise false.</returns>
    public bool TryConsumeResult([NotNullWhen(returnValue: true)] out FileIOResult? result)
    {
        result = _pendingResult;

        if (result is null)
        {
            return false;
        }

        _pendingResult = null;
        return true;
    }

    public bool Update()
    {
        if (_savingTaskWrapper.Update())
        {
            if (_savingTaskWrapper.IsTaskCompletedSuccessfully)
            {
                _pendingResult = _savingTaskWrapper.Result;
            }
            else if (_savingTaskWrapper.IsTaskFaulted)
            {
                _logger.LogError(_savingTaskWrapper.Exception, "An asynchronous saving work was faulted.");
                _pendingResult = FileIOResult.Failure(new FileIOError(
                    FileIOErrorCode.AsyncTaskFaulted,
                    $"The saving work is faulted:\n{_savingTaskWrapper.Exception?.Message ?? "<no message>"}"));
            }
            else if (_savingTaskWrapper.IsTaskCanceled)
            {
                _pendingResult = FileIOResult.Failure(new FileIOError(
                    FileIOErrorCode.AsyncTaskCanceled,
                    "The saving work is canceled."));
            }

            _savingTaskWrapper.ClearResult();
            return true;
        }

        return false;
    }
}
