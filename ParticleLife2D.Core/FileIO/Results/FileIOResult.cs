using System;

namespace ParticleLife2D.Core.FileIO.Results;

public sealed class FileIOResult : FileIOResultBase
{
    private FileIOResult(bool isSuccess, FileIOError? error) : base(isSuccess, error)
    {

    }

    public static FileIOResult Success()
    {
        return new FileIOResult(true, null);
    }

    public static FileIOResult Failure(FileIOError error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new FileIOResult(false, error);
    }
}

public sealed class FileIOResult<TValue> : FileIOResultBase
{
    /// <summary>The return value from called method.</summary>
    /// <remarks>This value should be non-null if the result is success.</remarks>
    public TValue? Value { get; }

    private FileIOResult(bool isSuccess, TValue? value, FileIOError? error) : base(isSuccess, error)
    {
        Value = value;
    }

    public static FileIOResult<TValue> Success(TValue value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new FileIOResult<TValue>(true, value, null);
    }

    public static FileIOResult<TValue> Failure(FileIOError error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new FileIOResult<TValue>(false, default, error);
    }
}
