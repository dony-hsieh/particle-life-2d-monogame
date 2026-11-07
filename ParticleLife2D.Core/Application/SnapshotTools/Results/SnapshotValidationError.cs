namespace ParticleLife2D.Core.Application.SnapshotTools.Results;

public enum SnapshotValidationErrorCode
{
    InvalidArrayLength,
    InvalidTypeId,
    InvalidMatrixFormat,
    ValueOutOfRange
}

public record SnapshotValidationError
{
    public SnapshotValidationErrorCode Code { get; }
    public string Message { get; }
    public string Property { get; }
    public string? RawValue { get; }

    public SnapshotValidationError(
        SnapshotValidationErrorCode code,
        string message,
        string property,
        string? rawValue = null)
    {
        Code = code;
        Message = message;
        Property = property;
        RawValue = rawValue;
    }
}
