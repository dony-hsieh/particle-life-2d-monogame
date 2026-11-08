using System;
using System.IO;

namespace ParticleLife2D.Core.Application;

public class AppDataPaths : IAppDataPaths
{
    public string RootDirectory { get; }
    public string SnapshotDirectory { get; }
    public string LogDirectory { get; }

    public AppDataPaths()
    {
        RootDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ParticleLife2D");

        SnapshotDirectory = Path.Combine(RootDirectory, "Snapshots");

        LogDirectory = Path.Combine(RootDirectory, "Logs");
    }
}
