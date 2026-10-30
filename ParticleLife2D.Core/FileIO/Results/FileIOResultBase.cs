namespace ParticleLife2D.Core.FileIO.Results;

public abstract class FileIOResultBase
{
    public bool IsSuccess { get; }
    public FileIOError? Error { get; }

    protected FileIOResultBase(bool isSuccess, FileIOError? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }
}
