using ParticleLife2D.Core.FileIO.Results;
using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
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
        WriteIndented = true
    };

    public async Task<FileIOResult<T?>> LoadAsync<T>(string filepath) where T : class
    {
        try
        {
            using FileStream fileStream = new(filepath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return FileIOResult<T?>.Success(await JsonSerializer.DeserializeAsync<T>(fileStream, _deserializeOptions));
        }
        catch (FileNotFoundException ex)
        {
            Debug.WriteLine(ex);
            return FileIOResult<T?>.Failure(new FileIOError(
                FileIOErrorCode.FileNotFoundError, ex.Message, filepath: filepath));
        }
        catch (JsonException ex)
        {
            Debug.WriteLine(ex);
            return FileIOResult<T?>.Failure(new FileIOJsonError(
                ex.Message,
                filepath: filepath,
                lineNumber: ex.LineNumber,
                bytePositionInLine: ex.BytePositionInLine));
        }
        catch (NotSupportedException ex)
        {
            Debug.WriteLine(ex);
            return FileIOResult<T?>.Failure(new FileIOError(
                FileIOErrorCode.NotSupportedError, ex.Message, filepath: filepath));
        }
        catch (UnauthorizedAccessException ex)
        {
            Debug.WriteLine(ex);
            return FileIOResult<T?>.Failure(new FileIOError(
                FileIOErrorCode.UnauthorizedAccessError, ex.Message, filepath: filepath));
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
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
            Debug.WriteLine(ex);
            return FileIOResult<T?>.Failure(new FileIOJsonError(
                ex.Message,
                lineNumber: ex.LineNumber,
                bytePositionInLine: ex.BytePositionInLine,
                jsonPath: ex.Path));
        }
        catch (NotSupportedException ex)
        {
            Debug.WriteLine(ex);
            return FileIOResult<T?>.Failure(new FileIOError(
                FileIOErrorCode.NotSupportedError, ex.Message));
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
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
        catch (FileNotFoundException ex)
        {
            Debug.WriteLine(ex);
            return FileIOResult.Failure(new FileIOError(
                FileIOErrorCode.FileNotFoundError, ex.Message, filepath: filepath));
        }
        catch (NotSupportedException ex)
        {
            Debug.WriteLine(ex);
            return FileIOResult.Failure(new FileIOError(
                FileIOErrorCode.NotSupportedError, ex.Message, filepath: filepath));
        }
        catch (UnauthorizedAccessException ex)
        {
            Debug.WriteLine(ex);
            return FileIOResult.Failure(new FileIOError(
                FileIOErrorCode.UnauthorizedAccessError, ex.Message, filepath: filepath));
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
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
            Debug.WriteLine(ex);
            return FileIOResult.Failure(new FileIOError(
                FileIOErrorCode.NotSupportedError, ex.Message));
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            return FileIOResult.Failure(new FileIOError(
                FileIOErrorCode.GenericError, ex.Message));
        }
    }
}
