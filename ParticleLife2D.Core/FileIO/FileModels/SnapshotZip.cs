using System.Collections.Generic;

namespace ParticleLife2D.Core.FileIO.FileModels;

public class SnapshotZip
{
    public required ManifestJson Manifest { get; set; }
    public RuleParameterJson? RuleParameter { get; set; }
    public SimulationSettingJson? SimulationSetting { get; set; }
    public List<ParticleCsv>? ParticleSnapshot { get; set; }
}
