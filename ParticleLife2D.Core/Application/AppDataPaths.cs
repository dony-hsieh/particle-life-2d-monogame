using System;
using System.IO;

namespace ParticleLife2D.Core.Application;

public class AppDataPaths
{
    public string RootDirectory { get; }
    public string SnapshotDirectory { get; }

    public AppDataPaths()
    {
        RootDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ParticleLife2D");

        SnapshotDirectory = Path.Combine(RootDirectory, "Snapshots");
    }
}
