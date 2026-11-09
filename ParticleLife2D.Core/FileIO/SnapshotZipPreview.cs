using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ParticleLife2D.Core.FileIO.FileModels;
using ParticleLife2D.Core.FileIO.Results;
using System;
using System.Collections.Generic;
using System.IO;

namespace ParticleLife2D.Core.FileIO;

public class SnapshotZipPreview
{
    private class RequestItem
    {
        public required int RequestId { get; set; }
        public required string RequestFilepath { get; set; }
        public required DateTime LastWriteTime { get; set; }
        public ManifestJson? Manifest { get; set; }
        public FileIOError? Error { get; set; }
    }

    private record MemoryCacheItem
    {
        public required DateTime LastWriteTime { get; init; }
        public required ManifestJson? Manifest { get; init; }
        public required FileIOError? Error { get; init; }
    }

    private readonly SnapshotZipFileTool _snapshotZipFileTool;
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<SnapshotZipPreview> _logger;
    private readonly HashSet<FileIOErrorCode> _negativeCachingErrors;

    private TaskWrapper<RequestItem> _previewTaskWrapper;
    private ManifestJson? _preview;
    private FileIOError? _error;
    private RequestItem? _pendingRequest;
    private int _latestRequestId;
    private int _handlingRequestId;

    public ManifestJson? Preview => _preview;
    public FileIOError? Error => _error;

    /// <summary>
    /// This property can be used to trace the latest completed work.
    /// </summary>
    public int LatestUpdatedId { get; private set; }

    public SnapshotZipPreview(SnapshotZipFileTool snapshotZipFileTool,
                              IMemoryCache memoryCache,
                              ILogger<SnapshotZipPreview> logger)
    {
        _snapshotZipFileTool = snapshotZipFileTool;
        _memoryCache = memoryCache;
        _logger = logger;

        _negativeCachingErrors = [
            FileIOErrorCode.CsvError,
            FileIOErrorCode.JsonError,
            FileIOErrorCode.ZipError,
            FileIOErrorCode.NotSupportedError,
            FileIOErrorCode.UnauthorizedAccessError
        ];

        _previewTaskWrapper = new TaskWrapper<RequestItem>();
        _preview = null;
        _error = null;
        _pendingRequest = null;
        _latestRequestId = 0;
        _handlingRequestId = 0;
        LatestUpdatedId = 0;
    }

    public void RequestPreview(string filepath)
    {
        // Always increase _latestRequestId
        _latestRequestId++;

        if (string.IsNullOrWhiteSpace(filepath))
        {
            HandleInvalidRequest();
            return;
        }

        FileInfo fileInfo = new(filepath);
        if (!fileInfo.Exists)
        {
            HandleInvalidRequest();
            return;
        }

        // Try to get the cached preview
        if (_memoryCache.TryGetValue(filepath, out MemoryCacheItem? cacheItem))
        {
            // Check if LastWriteTime is matched
            if (cacheItem!.LastWriteTime == fileInfo.LastWriteTimeUtc)
            {
                LatestUpdatedId = _latestRequestId;
                _pendingRequest = null;
                _preview = cacheItem.Manifest;
                _error = cacheItem.Error;
                return;
            }
            else
            {
                // Remove old cache if the file was modified
                _memoryCache.Remove(filepath);
            }
        }

        // Request loading the preview if it is not in the cache
        _pendingRequest = new RequestItem()
        {
            RequestId = _latestRequestId,
            RequestFilepath = filepath,
            LastWriteTime = fileInfo.LastWriteTimeUtc,
            Manifest = null,
            Error = null
        };
    }

    public bool Update()
    {
        // Begins a new task when _loadingManifestTask is on standby and there is a newer task id.
        if (_previewTaskWrapper.IsNextTaskAvailable && _pendingRequest is not null)
        {
            RequestItem request = _pendingRequest;
            _handlingRequestId = request.RequestId;

            _previewTaskWrapper.Begin(async (token) =>
            {
                var manifestResult = await _snapshotZipFileTool.ExtractManifestAsync(request.RequestFilepath);

                if (manifestResult.IsSuccess)
                {
                    request.Manifest = manifestResult.Value;
                    request.Error = null;
                }
                else
                {
                    request.Manifest = null;
                    request.Error = manifestResult.Error;
                }

                return request;
            });

            _pendingRequest = null;
        }

        // Access the result of the task after the task was just completed
        if (_previewTaskWrapper.Update())
        {
            if (_previewTaskWrapper.IsTaskCompletedSuccessfully)
            {
                RequestItem request = _previewTaskWrapper.Result;

                if (request.RequestId == _latestRequestId)
                {
                    LatestUpdatedId = request.RequestId;

                    // The fields can only be overriden if the task's request id matches _latestRequestId.
                    _preview = request.Manifest;
                    _error = request.Error;

                    bool isNegativeCaching = request.Manifest is null
                        && request.Error is not null
                        && _negativeCachingErrors.Contains(request.Error.Code);

                    if (request.Manifest is not null || isNegativeCaching)
                    {
                        // Add the manifest into cache
                        // (including negative caching which determined by error codes in _negativeCachingErrors)
                        MemoryCacheItem item = new()
                        {
                            LastWriteTime = request.LastWriteTime,
                            Manifest = request.Manifest,
                            Error = request.Error
                        };

                        MemoryCacheEntryOptions options = new()
                        {
                            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(isNegativeCaching ? 120 : 300),
                            Size = 1
                        };

                        _memoryCache.Set(request.RequestFilepath, item, options);
                    }
                }
            }
            else if (_previewTaskWrapper.IsTaskFaulted && _handlingRequestId == _latestRequestId)
            {
                _logger.LogError(_previewTaskWrapper.Exception, "An asynchronous preview work was faulted.");
                LatestUpdatedId = _handlingRequestId;
                _preview = null;
                _error = new FileIOError(
                    FileIOErrorCode.AsyncTaskFaulted,
                    $"The preview work is faulted:\n{_previewTaskWrapper.Exception?.Message ?? "<no message>"}");
            }
            else if (_previewTaskWrapper.IsTaskCanceled && _handlingRequestId == _latestRequestId)
            {
                LatestUpdatedId = _handlingRequestId;
                _preview = null;
                _error = new FileIOError(
                    FileIOErrorCode.AsyncTaskCanceled,
                    "The preview work is canceled.");
            }

            _previewTaskWrapper.ClearResult();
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
        _preview = null;
        _error = new FileIOError(FileIOErrorCode.GenericError, "Invalid request for snapshot preview.");
    }
}
