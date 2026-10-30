using ParticleLife2D.Core.FileIO.FileModels;
using ParticleLife2D.Core.FileIO.Results;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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

    private TaskWrapper<RequestItem> _listingTaskWrapper;
    private List<SnapshotZipFileInfo> _fileInfos;
    private FileIOError? _error;
    private RequestItem? _pendingRequest;
    private int _latestRequestId;

    public IReadOnlyList<SnapshotZipFileInfo> FileInfos => _fileInfos;
    public FileIOError? Error => _error;

    public SnapshotZipLister()
    {
        _listingTaskWrapper = new TaskWrapper<RequestItem>();
        _fileInfos = [];
        _error = null;
        _pendingRequest = null;
        _latestRequestId = 0;
    }

    public void RequestListingFiles(string directoryPath)
    {
        if (string.IsNullOrWhiteSpace(directoryPath))
        {
            HandleInvalidRequest();
            return;
        }

        _latestRequestId++;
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
                    Debug.WriteLine(ex);
                    request.FileInfos = null;
                    request.Error = new FileIOError(FileIOErrorCode.DirectoryNotFoundError, ex.Message);
                    return request;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex);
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
                    // The fields can only be overriden if the task's request id matches _latestRequestId.
                    _fileInfos = request.FileInfos ?? [];
                    _error = request.Error;
                }
            }

            _listingTaskWrapper.ClearResult();
            return true;
        }

        return false;
    }

    private void HandleInvalidRequest()
    {
        // The invalid request is also considered a request that returning an null preview.
        _latestRequestId++;
        _pendingRequest = null;
        _fileInfos = [];
        _error = new FileIOError(FileIOErrorCode.GenericError, "Invalid request for listing snapshot file infos.");
    }
}
