using Microsoft.Extensions.Caching.Memory;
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

    private class MemoryCacheItem
    {
        public required DateTime LastWriteTime { get; set; }
        public required ManifestJson? Manifest { get; set; }
    }

    private readonly SnapshotZipFileTool _snapshotZipFileTool;
    private readonly IMemoryCache _memoryCache;
    private readonly HashSet<FileIOErrorCode> _negativeCachingErrors;

    private TaskWrapper<RequestItem> _loadingTaskWrapper;
    private ManifestJson? _preview;
    private FileIOError? _error;
    private RequestItem? _pendingRequest;
    private int _latestRequestId;

    public ManifestJson? Preview => _preview;
    public FileIOError? Error => _error;

    public SnapshotZipPreview(SnapshotZipFileTool snapshotZipFileTool, IMemoryCache memoryCache)
    {
        _snapshotZipFileTool = snapshotZipFileTool;
        _memoryCache = memoryCache;

        _negativeCachingErrors = [
            FileIOErrorCode.CsvError,
            FileIOErrorCode.JsonError,
            FileIOErrorCode.InvalidDataError,
            FileIOErrorCode.NotSupportedError,
            FileIOErrorCode.UnauthorizedAccessError
        ];

        _loadingTaskWrapper = new TaskWrapper<RequestItem>();
        _preview = null;
        _error = null;
        _pendingRequest = null;
        _latestRequestId = 0;
    }

    public void RequestPreview(string filepath)
    {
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
                _latestRequestId++;
                _pendingRequest = null;
                _preview = cacheItem.Manifest;
                _error = null;
                return;
            }
            else
            {
                // Remove old cache if the file was modified
                _memoryCache.Remove(filepath);
            }
        }

        // Request loading the preview if it is not in the cache
        _latestRequestId++;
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
        if (_loadingTaskWrapper.IsNextTaskAvailable && _pendingRequest is not null)
        {
            RequestItem request = _pendingRequest;
            _loadingTaskWrapper.Begin(async (token) =>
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
        if (_loadingTaskWrapper.Update())
        {
            if (_loadingTaskWrapper.IsTaskCompletedSuccessfully)
            {
                RequestItem request = _loadingTaskWrapper.Result;

                if (request.RequestId == _latestRequestId)
                {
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
                            Manifest = request.Manifest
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

            _loadingTaskWrapper.ClearResult();
            return true;
        }

        return false;
    }

    private void HandleInvalidRequest()
    {
        // The invalid request is also considered a request that returning an null preview.
        _latestRequestId++;
        _pendingRequest = null;
        _preview = null;
        _error = new FileIOError(FileIOErrorCode.GenericError, "Invalid request for snapshot preview.");
    }
}
