using CsvHelper;
using System;
using System.Text.Json;

namespace ParticleLife2D.Core.FileIO.Results;

public enum FileIOErrorCode
{
    GenericError,
    AsyncTaskCanceled,
    AsyncTaskFaulted,
    CsvError,
    DirectoryNotFoundError,
    FileNotFoundError,
    ZipError,
    JsonError,
    NotSupportedError,
    UnauthorizedAccessError,
    ZipEntryNotFoundError
}

public record FileIOError
{
    public FileIOErrorCode Code { get; }
    public string Message { get; }
    public string? Filepath { get; private init; }
    public string? EntryName { get; private init; }

    public FileIOError(
        FileIOErrorCode code,
        string message,
        string? filepath = null,
        string? entryName = null)
    {
        Code = code;
        Message = message;
        Filepath = filepath;
        EntryName = entryName;
    }

    public FileIOError WithContext(string? filepath, string? entryName)
    {
        return this with
        {
            Filepath = filepath,
            EntryName = entryName
        };
    }
}

public sealed record FileIOJsonError : FileIOError
{
    /// <inheritdoc cref="JsonException.LineNumber"/>
    public long? LineNumber { get; }

    /// <inheritdoc cref="JsonException.BytePositionInLine"/>
    public long? BytePositionInLine { get; }

    /// <inheritdoc cref="JsonException.Path"/>
    public string? JsonPath { get; }

    public FileIOJsonError(
        string message,
        string? filepath = null,
        string? entryName = null,
        long? lineNumber = null,
        long? bytePositionInLine = null,
        string? jsonPath = null)
        : base(FileIOErrorCode.JsonError, message, filepath: filepath, entryName: entryName)
    {
        LineNumber = lineNumber;
        BytePositionInLine = bytePositionInLine;
        JsonPath = jsonPath;
    }
}

public sealed record FileIOCsvError : FileIOError
{
    /// <inheritdoc cref="CsvFormatException.LineNumber"/>
    /// <remarks>RecordNumber may be less than LineNumber if records are ignored.</remarks>
    public long? LineNumber { get; }

    /// <inheritdoc cref="CsvFormatException.RecordNumber"/>
    /// <remarks>RecordNumber may be less than LineNumber if records are ignored.</remarks>
    public long? RecordNumber { get; }

    /// <summary>The current zero-based field index.</summary>
    public int? FieldIndex { get; }

    /// <summary>The header name of current field.</summary>
    public string? FieldHeader { get; }

    /// <inheritdoc cref="CsvRecordError.RawRecord"/>
    public string? RawRecord { get; }

    public FileIOCsvError(
        string message,
        string? filepath = null,
        string? entryName = null,
        int? fieldIndex = null,
        long? lineNumber = null,
        long? recordNumber = null,
        string? fieldHeader = null,
        string? rawRecord = null)
        : base(FileIOErrorCode.CsvError, message, filepath: filepath, entryName: entryName)
    {
        LineNumber = lineNumber;
        RecordNumber = recordNumber;
        FieldIndex = fieldIndex;
        FieldHeader = fieldHeader;
        RawRecord = rawRecord;
    }

    /// <summary>
    /// A factory method to convert a CsvFormatException to a FileIOCsvError.
    /// </summary>
    public static FileIOCsvError Create(CsvFormatException exception,
                                        string message,
                                        string? filepath = null,
                                        string? entryName = null,
                                        string? rawRecord = null)
    {
        ArgumentNullException.ThrowIfNull(exception);

        return new FileIOCsvError(
            message,
            filepath: filepath,
            entryName: entryName,
            fieldIndex: exception.FieldIndex > -1 ? exception.FieldIndex : null,
            lineNumber: exception.LineNumber > 0 ? exception.LineNumber : null,
            recordNumber: exception.RecordNumber > 0 ? exception.RecordNumber : null,
            fieldHeader: exception.Member,
            rawRecord: rawRecord);
    }
}
