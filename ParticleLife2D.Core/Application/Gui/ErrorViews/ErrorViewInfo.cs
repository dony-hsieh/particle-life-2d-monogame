using ParticleLife2D.Core.Application.SnapshotTools.Results;
using ParticleLife2D.Core.FileIO.Results;
using System;
using System.Linq;

namespace ParticleLife2D.Core.Application.Gui.ErrorViews;

public record ErrorViewInfo
{
    public required string Title { get; init; }
    public string? Body { get; init; }
    public ErrorDetailItem[] Details { get; init; } = [];
    public string? ExceptionMessage { get; init; }

    /// <summary>
    /// Convert a <b>FileIOError</b> object to an <b>ErrorViewInfo</b> object.
    /// </summary>
    public static ErrorViewInfo Create(in FileIOError error)
    {
        ArgumentNullException.ThrowIfNull(error);

        // "GenericError" and "NotSupportedError" are considered inner exception.
        return error.Code switch
        {
            FileIOErrorCode.AsyncTaskCanceled => new ErrorViewInfo()
            {
                Title = "Operation Canceled"
            },
            FileIOErrorCode.AsyncTaskFaulted => new ErrorViewInfo()
            {
                Title = "Operation Abnormally Terminated",
                Body = "The operation is abnormally terminated since unexpected errors.",
                Details = [ErrorDetailItem.FilePath(error.Filepath ?? "?")],
                ExceptionMessage = error.Message
            },
            FileIOErrorCode.CsvError => new ErrorViewInfo()
            {
                Title = "Invalid CSV",
                Body = "The CSV file may be malformed or a field that cannot be resolved.",
                Details = CreateCsvErrorDetails((FileIOCsvError)error),
                ExceptionMessage = error.Message
            },
            FileIOErrorCode.DirectoryNotFoundError => new ErrorViewInfo()
            {
                Title = "Directory Not Found",
                Body = $"The path ({error.Filepath ?? "?"}) is not found."
            },
            FileIOErrorCode.FileNotFoundError => new ErrorViewInfo()
            {
                Title = "File Not Found",
                Body = $"The path ({error.Filepath ?? "?"}) is not found."
            },
            FileIOErrorCode.ZipError => new ErrorViewInfo()
            {
                Title = "Invalid ZIP",
                Body = "The file is not a valid ZIP archive, or it may be corrupt.",
                Details = [ErrorDetailItem.FilePath(error.Filepath ?? "?")]
            },
            FileIOErrorCode.JsonError => new ErrorViewInfo()
            {
                Title = "Invalid JSON",
                Body = "The JSON file may be malformed or a text that cannot be resolved.",
                Details = CreateJsonErrorDetails((FileIOJsonError)error),
                ExceptionMessage = error.Message
            },
            FileIOErrorCode.UnauthorizedAccessError => new ErrorViewInfo()
            {
                Title = "Access Denied",
                Body = $"Has no necessary permissions to access the path ({error.Filepath ?? "?"})",
            },
            FileIOErrorCode.ZipEntryNotFoundError => new ErrorViewInfo()
            {
                Title = "File Not Found",
                Body = $"The file ({error.EntryName ?? "?"}) is not found in the ZIP file.",
                Details = [ErrorDetailItem.FilePath(error.Filepath ?? "?")]
            },
            _ => new ErrorViewInfo()  // Inner exceptions are handled in default case
            {
                Title = "Unexpected Error",
                Body = "Check details for more information.",
                Details = [
                    ErrorDetailItem.FilePath(error.Filepath ?? "?"),
                    ErrorDetailItem.FileInZip(error.EntryName ?? "?")
                ],
                ExceptionMessage = error.Message
            }
        };
    }

    /// <summary>
    /// Convert a <b>SnapshotValidationError</b> object to an <b>ErrorViewInfo</b> object.
    /// </summary>
    public static ErrorViewInfo Create(in SnapshotValidationError error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return error.Code switch
        {
            SnapshotValidationErrorCode.InvalidArrayLength => new ErrorViewInfo()
            {
                Title = "Invalid Array",
                Body = error.Message,
                Details = [
                    ErrorDetailItem.Property(error.Property),
                    ErrorDetailItem.RawValue(error.RawValue ?? "?")
                ]
            },
            SnapshotValidationErrorCode.InvalidTypeId => new ErrorViewInfo()
            {
                Title = "Invalid Type Id",
                Body = error.Message,
                Details = [
                    ErrorDetailItem.Property(error.Property),
                    ErrorDetailItem.RawValue(error.RawValue ?? "?")
                ]
            },
            SnapshotValidationErrorCode.InvalidMatrixFormat => new ErrorViewInfo()
            {
                Title = "Invalid Matrix Format",
                Body = error.Message,
                Details = [
                    ErrorDetailItem.Property(error.Property),
                    ErrorDetailItem.RawValue(error.RawValue ?? "?")
                ]
            },
            SnapshotValidationErrorCode.ValueOutOfRange => new ErrorViewInfo()
            {
                Title = "Invalid Value",
                Body = error.Message,
                Details = [
                    ErrorDetailItem.Property(error.Property),
                    ErrorDetailItem.RawValue(error.RawValue ?? "?")
                ]
            },
            _ => new ErrorViewInfo() { Title = "Unexpected Validation Error" }
        };
    }

    private static ErrorDetailItem[] CreateCsvErrorDetails(in FileIOCsvError error)
    {
        return [
            ErrorDetailItem.FilePath(error.Filepath ?? "?"),
            ErrorDetailItem.FileInZip(error.EntryName ?? "?"),
            new ErrorDetailItem(
                "#Line / #Record",
                $"{error.LineNumber.ToString() ?? "?"} / {error.RecordNumber.ToString() ?? "?"}"),
            new ErrorDetailItem("#Field", $"{(error.FieldIndex + 1).ToString() ?? "?"}"),
            new ErrorDetailItem("Field Header", error.FieldHeader?.Split('.').Last() ?? "?"),
            new ErrorDetailItem("Raw Record", error.RawRecord ?? "?")
        ];
    }

    private static ErrorDetailItem[] CreateJsonErrorDetails(in FileIOJsonError error)
    {
        return [
            ErrorDetailItem.FilePath(error.Filepath ?? "?"),
            ErrorDetailItem.FileInZip(error.EntryName ?? "?"),
            new ErrorDetailItem("#Line", (error.LineNumber + 1).ToString() ?? "?"),
            new ErrorDetailItem("#Byte (In Line)", (error.BytePositionInLine + 1).ToString() ?? "?"),
            new ErrorDetailItem("JSON Path", error.JsonPath ?? "?")
        ];
    }
}
