using CsvHelper;

namespace ParticleLife2D.Core.FileIO.FileModels;

[CsvRecord]
public partial class ParticleCsv
{
    public int TypeId { get; set; }
    public float PositionX { get; set; }
    public float PositionY { get; set; }
    public float VelocityX { get; set; }
    public float VelocityY { get; set; }
    public float LocalDensity { get; set; }
}
