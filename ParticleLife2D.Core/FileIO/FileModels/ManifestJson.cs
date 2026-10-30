namespace ParticleLife2D.Core.FileIO.FileModels;

public class ManifestJson
{
    public required string Version { get; set; }
    public required string Name { get; set; }
    public string Description { get; set; } = "";
    public required ContainedFilenameJson ContainedFilename { get; set; }
}
