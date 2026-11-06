using CsvHelper;
using ParticleLife2D.Core.FileIO.Results;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParticleLife2D.Core.FileIO;

public class CsvFileTool
{
    private readonly FileStreamOptions _streamReaderOptions = new()
    {
        Mode = FileMode.Open,
        Access = FileAccess.Read,
        Share = FileShare.Read
    };
    private readonly FileStreamOptions _streamWriterOptions = new()
    {
        Mode = FileMode.Create,
        Access = FileAccess.Write,
        Share = FileShare.Read
    };
    private readonly CsvReaderOptions _csvReaderOptions = new()
    {
        HasHeader = true,
        TrackLineNumbers = true,
        Separator = ',',
        Encoding = Encoding.UTF8
    };
    private readonly CsvWriterOptions _csvWriterOptions = new()
    {
        HasHeader = true,
        Separator = ','
    };

    public async Task<FileIOResult<List<T>?>> LoadAsync<T>(string filepath) where T : class
    {
        // Sets a callback to get raw record string which is from CsvRecordError
        string? rawRecord = null;
        CsvReaderOptions innerOptions = _csvReaderOptions with
        {
            OnRecordError = (error) =>
            {
                rawRecord = error.RawRecord;
                return false;  // Returns false to throw exception
            }
        };

        try
        {
            using StreamReader reader = new(filepath, _streamReaderOptions);
            using CsvReader csv = CsvReader.Create(reader, innerOptions);
            return FileIOResult<List<T>?>.Success(await csv.GetRecordsAsync<T>().ToListAsync());
        }
        catch (FileNotFoundException ex)
        {
            Debug.WriteLine(ex);
            return FileIOResult<List<T>?>.Failure(new FileIOError(
                FileIOErrorCode.FileNotFoundError, ex.Message, filepath: filepath));
        }
        catch (DirectoryNotFoundException ex)
        {
            Debug.WriteLine(ex);
            return FileIOResult<List<T>?>.Failure(new FileIOError(
                FileIOErrorCode.DirectoryNotFoundError, ex.Message, filepath: filepath));
        }
        catch (CsvFormatException ex)
        {
            Debug.WriteLine(ex);

            if (ex.InnerException is not null)
            {
                Debug.WriteLine(ex.InnerException);
            }

            return FileIOResult<List<T>?>.Failure(FileIOCsvError.Create(
                ex, ex.Message, filepath: filepath, rawRecord: rawRecord));
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            return FileIOResult<List<T>?>.Failure(new FileIOError(
                FileIOErrorCode.GenericError, ex.Message, filepath: filepath));
        }
    }

    public async Task<FileIOResult<List<T>?>> LoadAsync<T>(Stream stream) where T : class
    {
        // Sets a callback to get raw record string which is from CsvRecordError
        string? rawRecord = null;
        CsvReaderOptions innerOptions = _csvReaderOptions with
        {
            OnRecordError = (error) =>
            {
                rawRecord = error.RawRecord;
                return false;  // Returns false to throw exception
            }
        };

        try
        {
            using StreamReader reader = new(stream);
            using CsvReader csv = CsvReader.Create(reader, innerOptions);
            return FileIOResult<List<T>?>.Success(await csv.GetRecordsAsync<T>().ToListAsync());
        }
        catch (CsvFormatException ex)
        {
            Debug.WriteLine(ex);

            if (ex.InnerException is not null)
            {
                Debug.WriteLine(ex.InnerException);
            }

            return FileIOResult<List<T>?>.Failure(FileIOCsvError.Create(ex, ex.Message, rawRecord: rawRecord));
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            return FileIOResult<List<T>?>.Failure(new FileIOError(
                FileIOErrorCode.GenericError, ex.Message));
        }
    }

    public async Task<FileIOResult> SaveAsync<T>(IReadOnlyList<T> objects, string filepath) where T : class
    {
        try
        {
            using StreamWriter writer = new(filepath, _streamWriterOptions);
            using CsvWriter csv = CsvWriter.Create(writer, _csvWriterOptions);
            await csv.WriteRecordsAsync(objects);
            return FileIOResult.Success();
        }
        catch (CsvFormatException ex)
        {
            Debug.WriteLine(ex);

            if (ex.InnerException is not null)
            {
                Debug.WriteLine(ex.InnerException);
            }

            return FileIOResult.Failure(FileIOCsvError.Create(ex, ex.Message, filepath: filepath));
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            return FileIOResult.Failure(new FileIOError(
                FileIOErrorCode.GenericError, ex.Message, filepath: filepath));
        }
    }

    public async Task<FileIOResult> SaveAsync<T>(IReadOnlyList<T> objects, Stream stream) where T : class
    {
        try
        {
            using StreamWriter writer = new(stream);
            using CsvWriter csv = CsvWriter.Create(writer, _csvWriterOptions);
            await csv.WriteRecordsAsync(objects);
            return FileIOResult.Success();
        }
        catch (CsvFormatException ex)
        {
            Debug.WriteLine(ex);

            if (ex.InnerException is not null)
            {
                Debug.WriteLine(ex.InnerException);
            }

            return FileIOResult.Failure(FileIOCsvError.Create(ex, ex.Message));
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            return FileIOResult.Failure(new FileIOError(
                FileIOErrorCode.GenericError, ex.Message));
        }
    }
}
