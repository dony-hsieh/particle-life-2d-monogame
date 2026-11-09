using Microsoft.Extensions.Logging;
using ParticleLife2D.Core.FileIO.FileModels;
using ParticleLife2D.Core.FileIO.Results;
using System;
using System.Collections.Generic;
using System.IO;

namespace ParticleLife2D.Core.FileIO;

public class SnapshotZipLister
{
    private class RequestItem
    {
        public required int RequestId { get; set; }
        public required string RequestDirectoryPath { get; set; }
        public List<SnapshotZipFileInfo>? FileInfos { get; set; }
        public FileIOError? Error { get; set; }
    }

    private readonly ILogger<SnapshotZipLister> _logger;

    private TaskWrapper<RequestItem> _listingTaskWrapper;
    private List<SnapshotZipFileInfo> _fileInfos;
    private FileIOError? _error;
    private RequestItem? _pendingRequest;
    private int _latestRequestId;
    private int _handlingRequestId;

    public IReadOnlyList<SnapshotZipFileInfo> FileInfos => _fileInfos;
    public FileIOError? Error => _error;

    /// <summary>
    /// This property can be used to trace the latest completed work.
    /// </summary>
    public int LatestUpdatedId { get; private set; }

    public SnapshotZipLister(ILogger<SnapshotZipLister> logger)
    {
        _logger = logger;

        _listingTaskWrapper = new TaskWrapper<RequestItem>();
        _fileInfos = [];
        _error = null;
        _pendingRequest = null;
        _latestRequestId = 0;
        _handlingRequestId = 0;
        LatestUpdatedId = 0;
    }

    public void RequestListingFiles(string directoryPath)
    {
        // Always increase _latestRequestId
        _latestRequestId++;

        if (string.IsNullOrWhiteSpace(directoryPath))
        {
            HandleInvalidRequest();
            return;
        }

        _pendingRequest = new RequestItem()
        {
            RequestId = _latestRequestId,
            RequestDirectoryPath = directoryPath,
            FileInfos = null,
            Error = null
        };
    }

    public bool Update()
    {
        // Begins a new task when _listingTaskWrapper is on standby and there is a newer task id.
        if (_listingTaskWrapper.IsNextTaskAvailable && _pendingRequest is not null)
        {
            RequestItem request = _pendingRequest;
            _handlingRequestId = request.RequestId;

            _listingTaskWrapper.Begin((token) =>
            {
                try
                {
                    List<SnapshotZipFileInfo> fileInfos = [];

                    foreach (string filepath in Directory.EnumerateFiles(request.RequestDirectoryPath))
                    {
                        if (string.Equals(Path.GetExtension(filepath), ".zip", StringComparison.OrdinalIgnoreCase))
                        {
                            fileInfos.Add(new SnapshotZipFileInfo()
                            {
                                FullPath = filepath,
                                Filename = Path.GetFileName(filepath)
                            });
                        }
                    }

                    fileInfos.Sort(
                        (x, y) => string.Compare(x.Filename, y.Filename, StringComparison.OrdinalIgnoreCase));

                    request.FileInfos = fileInfos;
                    request.Error = null;
                    return request;
                }
                catch (DirectoryNotFoundException ex)
                {
                    _logger.LogError(ex, "Unable to list files from ({DirectoryPath}).", request.RequestDirectoryPath);
                    request.FileInfos = null;
                    request.Error = new FileIOError(
                        FileIOErrorCode.DirectoryNotFoundError,
                        ex.Message,
                        filepath: request.RequestDirectoryPath);
                    return request;
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Unexpected error occurred while listing files from ({DirectoryPath}).",
                        request.RequestDirectoryPath);
                    request.FileInfos = null;
                    request.Error = new FileIOError(FileIOErrorCode.GenericError, ex.Message);
                    return request;
                }
            });

            _pendingRequest = null;
        }

        // Access the result of the task after the task was just completed
        if (_listingTaskWrapper.Update())
        {
            if (_listingTaskWrapper.IsTaskCompletedSuccessfully)
            {
                RequestItem request = _listingTaskWrapper.Result;

                if (request.RequestId == _latestRequestId)
                {
                    LatestUpdatedId = request.RequestId;

                    // The fields can only be overriden if the task's request id matches _latestRequestId.
                    _fileInfos = request.FileInfos ?? [];
                    _error = request.Error;
                }
            }
            else if (_listingTaskWrapper.IsTaskFaulted && _handlingRequestId == _latestRequestId)
            {
                _logger.LogError(_listingTaskWrapper.Exception, "An asynchronous listing work was faulted.");
                LatestUpdatedId = _handlingRequestId;
                _fileInfos = [];
                _error = new FileIOError(
                    FileIOErrorCode.AsyncTaskFaulted,
                    $"The listing work is faulted:\n{_listingTaskWrapper.Exception?.Message ?? "<no message>"}");
            }
            else if (_listingTaskWrapper.IsTaskCanceled && _handlingRequestId == _latestRequestId)
            {
                LatestUpdatedId = _handlingRequestId;
                _fileInfos = [];
                _error = new FileIOError(
                    FileIOErrorCode.AsyncTaskCanceled,
                    "The listing work is canceled.");
            }

            _listingTaskWrapper.ClearResult();
            return true;
        }

        return false;
    }

    /// <summary>
    /// The invalid request is also considered a request that returning an null preview.
    /// </summary>
    private void HandleInvalidRequest()
    {
        // The invalid request is also considered a request that returning an null preview.
        _pendingRequest = null;
        _fileInfos = [];
        _error = new FileIOError(FileIOErrorCode.GenericError, "Invalid request for listing snapshot file infos.");
    }
}
