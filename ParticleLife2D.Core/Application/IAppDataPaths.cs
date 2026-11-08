namespace ParticleLife2D.Core.Application;

public interface IAppDataPaths
{
    public string RootDirectory { get; }
    public string SnapshotDirectory { get; }
    public string LogDirectory { get; }
}
