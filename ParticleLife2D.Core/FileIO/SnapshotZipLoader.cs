using Microsoft.Extensions.Logging;
using ParticleLife2D.Core.FileIO.FileModels;
using ParticleLife2D.Core.FileIO.Results;
using System.Diagnostics.CodeAnalysis;

namespace ParticleLife2D.Core.FileIO;

public class SnapshotZipLoader
{
    private readonly SnapshotZipFileTool _snapshotZipFileTool;
    private readonly ILogger<SnapshotZipLoader> _logger;

    private TaskWrapper<FileIOResult<SnapshotZip?>> _loadingTaskWrapper;
    private FileIOResult<SnapshotZip?>? _pendingResult;

    public bool CanLoadNextSnapshot => _pendingResult is null && _loadingTaskWrapper.IsNextTaskAvailable;

    public SnapshotZipLoader(SnapshotZipFileTool snapshotZipFileTool, ILogger<SnapshotZipLoader> logger)
    {
        _snapshotZipFileTool = snapshotZipFileTool;
        _logger = logger;

        _loadingTaskWrapper = new TaskWrapper<FileIOResult<SnapshotZip?>>();
        _pendingResult = null;
    }

    /// <summary>Request to load a snapshot file.</summary>
    /// <param name="filepath">The filepath of the snapshot file.</param>
    /// <returns>
    /// True if a new loading work is activated successfully. Otherwise false.
    /// </returns>
    public bool RequestLoading(string filepath)
    {
        if (_pendingResult is not null)
        {
            return false;
        }

        return _loadingTaskWrapper.Begin(
            async (token) => await _snapshotZipFileTool.LoadAsync(filepath));
    }

    /// <summary>
    /// Try to consume the result of work.
    /// </summary>
    /// <remarks>
    /// The newer request behaviors will be disabled until you explicitly consume the result.
    /// </remarks>
    /// <returns>True if the result is definitely consumed. Otherwise false.</returns>
    public bool TryConsumeResult([NotNullWhen(returnValue: true)] out FileIOResult<SnapshotZip?>? result)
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
        if (_loadingTaskWrapper.Update())
        {
            if (_loadingTaskWrapper.IsTaskCompletedSuccessfully)
            {
                _pendingResult = _loadingTaskWrapper.Result;
            }
            else if (_loadingTaskWrapper.IsTaskFaulted)
            {
                _logger.LogError(_loadingTaskWrapper.Exception, "An asynchronous loading work was faulted.");
                _pendingResult = FileIOResult<SnapshotZip?>.Failure(new FileIOError(
                    FileIOErrorCode.AsyncTaskFaulted,
                    $"The loading work is faulted:\n{_loadingTaskWrapper.Exception?.Message ?? "<no message>"}"));
            }
            else if (_loadingTaskWrapper.IsTaskCanceled)
            {
                _pendingResult = FileIOResult<SnapshotZip?>.Failure(new FileIOError(
                    FileIOErrorCode.AsyncTaskCanceled,
                    "The loading work is canceled."));
            }

            _loadingTaskWrapper.ClearResult();
            return true;
        }

        return false;
    }
}
