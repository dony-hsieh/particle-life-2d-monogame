using Microsoft.Extensions.Logging;
using ParticleLife2D.Core.FileIO.Results;
using System;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Threading.Tasks;

namespace ParticleLife2D.Core.FileIO;

public class JsonFileTool
{
    private readonly JsonSerializerOptions _deserializeOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        AllowTrailingCommas = true
    };
    private readonly JsonSerializerOptions _serializeOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    private readonly ILogger<JsonFileTool> _logger;

    public JsonFileTool(ILogger<JsonFileTool> logger)
    {
        _logger = logger;
    }

    public async Task<FileIOResult<T?>> LoadAsync<T>(string filepath) where T : class
    {
        try
        {
            using FileStream fileStream = new(filepath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return FileIOResult<T?>.Success(await JsonSerializer.DeserializeAsync<T>(fileStream, _deserializeOptions));
        }
        catch (FileNotFoundException ex)
        {
            return FileIOResult<T?>.Failure(new FileIOError(
                FileIOErrorCode.FileNotFoundError, ex.Message, filepath: filepath));
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to read JSON file ({Filepath}).", filepath);
            return FileIOResult<T?>.Failure(new FileIOJsonError(
                ex.Message,
                filepath: filepath,
                lineNumber: ex.LineNumber,
                bytePositionInLine: ex.BytePositionInLine));
        }
        catch (NotSupportedException ex)
        {
            _logger.LogError(ex, "Attempted an unsupported operation.");
            return FileIOResult<T?>.Failure(new FileIOError(
                FileIOErrorCode.NotSupportedError, ex.Message, filepath: filepath));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogError(ex, "Reading JSON file ({Filepath}) was denied.", filepath);
            return FileIOResult<T?>.Failure(new FileIOError(
                FileIOErrorCode.UnauthorizedAccessError, ex.Message, filepath: filepath));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred while reading JSON file ({Filepath}).", filepath);
            return FileIOResult<T?>.Failure(new FileIOError(
                FileIOErrorCode.GenericError, ex.Message, filepath: filepath));
        }
    }

    public async Task<FileIOResult<T?>> LoadAsync<T>(Stream stream) where T : class
    {
        try
        {
            return FileIOResult<T?>.Success(await JsonSerializer.DeserializeAsync<T>(stream, _deserializeOptions));
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to read JSON file stream.");
            return FileIOResult<T?>.Failure(new FileIOJsonError(
                ex.Message,
                lineNumber: ex.LineNumber,
                bytePositionInLine: ex.BytePositionInLine,
                jsonPath: ex.Path));
        }
        catch (NotSupportedException ex)
        {
            _logger.LogError(ex, "Attempted an unsupported operation.");
            return FileIOResult<T?>.Failure(new FileIOError(
                FileIOErrorCode.NotSupportedError, ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred while reading JSON file stream.");
            return FileIOResult<T?>.Failure(new FileIOError(
                FileIOErrorCode.GenericError, ex.Message));
        }
    }

    public async Task<FileIOResult> SaveAsync<T>(T fileObject, string filepath) where T : class
    {
        try
        {
            using FileStream fileStream = new(filepath, FileMode.Create, FileAccess.Write, FileShare.Read);
            await JsonSerializer.SerializeAsync(fileStream, fileObject, _serializeOptions);
            return FileIOResult.Success();
        }
        catch (NotSupportedException ex)
        {
            _logger.LogError(ex, "Attempted an unsupported operation.");
            return FileIOResult.Failure(new FileIOError(
                FileIOErrorCode.NotSupportedError, ex.Message, filepath: filepath));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogError(ex, "Writing JSON file ({Filepath}) was denied.", filepath);
            return FileIOResult.Failure(new FileIOError(
                FileIOErrorCode.UnauthorizedAccessError, ex.Message, filepath: filepath));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred while writing JSON file ({Filepath}).", filepath);
            return FileIOResult.Failure(new FileIOError(
                FileIOErrorCode.GenericError, ex.Message, filepath: filepath));
        }
    }

    public async Task<FileIOResult> SaveAsync<T>(T fileObject, Stream stream) where T : class
    {
        try
        {
            await JsonSerializer.SerializeAsync(stream, fileObject, _serializeOptions);
            return FileIOResult.Success();
        }
        catch (NotSupportedException ex)
        {
            _logger.LogError(ex, "Attempted an unsupported operation.");
            return FileIOResult.Failure(new FileIOError(
                FileIOErrorCode.NotSupportedError, ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred while writing JSON file stream.");
            return FileIOResult.Failure(new FileIOError(
                FileIOErrorCode.GenericError, ex.Message));
        }
    }
}
