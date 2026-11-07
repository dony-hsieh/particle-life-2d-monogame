using ParticleLife2D.Core.Application.SnapshotTools.Results;
using ParticleLife2D.Core.FileIO.Results;
using System;
using System.Linq;

namespace ParticleLife2D.Core.Application.Gui.ErrorRendering;

public record ErrorRenderingInfo
{
    public required string Title { get; init; }
    public string? Body { get; init; }
    public ErrorDetail[] Details { get; init; } = [];
    public string? ExceptionMessage { get; init; }

    public static ErrorRenderingInfo Create(in FileIOError error)
    {
        ArgumentNullException.ThrowIfNull(error);

        // "GenericError" and "NotSupportedError" are considered inner exception.
        return error.Code switch
        {
            FileIOErrorCode.AsyncTaskCanceled => new ErrorRenderingInfo()
            {
                Title = "Operation Canceled"
            },
            FileIOErrorCode.AsyncTaskFaulted => new ErrorRenderingInfo()
            {
                Title = "Operation Abnormally Terminated",
                Body = "The operation is abnormally terminated since unexpected errors.",
                Details = [ErrorDetail.FilePath(error.Filepath ?? "?")],
                ExceptionMessage = error.Message
            },
            FileIOErrorCode.CsvError => new ErrorRenderingInfo()
            {
                Title = "Invalid CSV",
                Body = "The CSV file may be malformed or a field that cannot be resolved.",
                Details = CreateCsvErrorDetails((FileIOCsvError)error),
                ExceptionMessage = error.Message
            },
            FileIOErrorCode.DirectoryNotFoundError => new ErrorRenderingInfo()
            {
                Title = "Directory Not Found",
                Body = $"The path ({error.Filepath ?? "?"}) is not found."
            },
            FileIOErrorCode.FileNotFoundError => new ErrorRenderingInfo()
            {
                Title = "File Not Found",
                Body = $"The path ({error.Filepath ?? "?"}) is not found."
            },
            FileIOErrorCode.ZipError => new ErrorRenderingInfo()
            {
                Title = "Invalid ZIP",
                Body = "The file is not a valid ZIP archive, or it may be corrupt.",
                Details = [ErrorDetail.FilePath(error.Filepath ?? "?")]
            },
            FileIOErrorCode.JsonError => new ErrorRenderingInfo()
            {
                Title = "Invalid JSON",
                Body = "The JSON file may be malformed or a text that cannot be resolved.",
                Details = CreateJsonErrorDetails((FileIOJsonError)error),
                ExceptionMessage = error.Message
            },
            FileIOErrorCode.UnauthorizedAccessError => new ErrorRenderingInfo()
            {
                Title = "Access Denied",
                Body = $"Has no necessary permissions to access the path ({error.Filepath ?? "?"})",
            },
            FileIOErrorCode.ZipEntryNotFoundError => new ErrorRenderingInfo()
            {
                Title = "File Not Found",
                Body = $"The file ({error.EntryName ?? "?"}) is not found in the ZIP file.",
                Details = [ErrorDetail.FilePath(error.Filepath ?? "?")]
            },
            _ => new ErrorRenderingInfo()  // Inner exceptions are handled in default case
            {
                Title = "Unexpected Error",
                Body = "Check details for more information.",
                Details = [
                    ErrorDetail.FilePath(error.Filepath ?? "?"),
                    ErrorDetail.FileInZip(error.EntryName ?? "?")
                ],
                ExceptionMessage = error.Message
            }
        };
    }

    public static ErrorRenderingInfo Create(in SnapshotValidationError error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return error.Code switch
        {
            SnapshotValidationErrorCode.InvalidArrayLength => new ErrorRenderingInfo()
            {
                Title = "Invalid Array",
                Body = error.Message,
                Details = [
                    ErrorDetail.Property(error.Property),
                    ErrorDetail.RawValue(error.RawValue ?? "?")
                ]
            },
            SnapshotValidationErrorCode.InvalidTypeId => new ErrorRenderingInfo()
            {
                Title = "Invalid Type Id",
                Body = error.Message,
                Details = [
                    ErrorDetail.Property(error.Property),
                    ErrorDetail.RawValue(error.RawValue ?? "?")
                ]
            },
            SnapshotValidationErrorCode.InvalidMatrixFormat => new ErrorRenderingInfo()
            {
                Title = "Invalid Matrix Format",
                Body = error.Message,
                Details = [
                    ErrorDetail.Property(error.Property),
                    ErrorDetail.RawValue(error.RawValue ?? "?")
                ]
            },
            SnapshotValidationErrorCode.ValueOutOfRange => new ErrorRenderingInfo()
            {
                Title = "Invalid Value",
                Body = error.Message,
                Details = [
                    ErrorDetail.Property(error.Property),
                    ErrorDetail.RawValue(error.RawValue ?? "?")
                ]
            },
            _ => new ErrorRenderingInfo() { Title = "Unexpected Validation Error" }
        };
    }

    private static ErrorDetail[] CreateCsvErrorDetails(in FileIOCsvError error)
    {
        return [
            ErrorDetail.FilePath(error.Filepath ?? "?"),
            ErrorDetail.FileInZip(error.EntryName ?? "?"),
            new ErrorDetail(
                "#Line / #Record",
                $"{error.LineNumber.ToString() ?? "?"} / {error.RecordNumber.ToString() ?? "?"}"),
            new ErrorDetail("#Field", $"{(error.FieldIndex + 1).ToString() ?? "?"}"),
            new ErrorDetail("Field Header", error.FieldHeader?.Split('.').Last() ?? "?"),
            new ErrorDetail("Raw Record", error.RawRecord ?? "?")
        ];
    }

    private static ErrorDetail[] CreateJsonErrorDetails(in FileIOJsonError error)
    {
        return [
            ErrorDetail.FilePath(error.Filepath ?? "?"),
            ErrorDetail.FileInZip(error.EntryName ?? "?"),
            new ErrorDetail("#Line", (error.LineNumber + 1).ToString() ?? "?"),
            new ErrorDetail("#Byte (In Line)", (error.BytePositionInLine + 1).ToString() ?? "?"),
            new ErrorDetail("JSON Path", error.JsonPath ?? "?")
        ];
    }
}

public record ErrorDetail
{
    public string Label { get; }
    public string Value { get; }

    public ErrorDetail(string label, string value)
    {
        Label = label;
        Value = value;
    }

    public static ErrorDetail FilePath(string value) => new("File Path", value);
    public static ErrorDetail FileInZip(string value) => new("File In ZIP", value);
    public static ErrorDetail Property(string value) => new("Property", value);
    public static ErrorDetail RawValue(string value) => new("Raw Value", value);
}
