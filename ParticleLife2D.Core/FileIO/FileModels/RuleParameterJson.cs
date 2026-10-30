namespace ParticleLife2D.Core.FileIO.FileModels;

public class RuleParameterJson
{
    public required ColorJson[] TypeColors { get; set; }
    public required RuleTableJson AttractionFactors { get; set; }
    public required RuleTableJson MinInteractionRadii { get; set; }
    public required RuleTableJson MaxInteractionRadii { get; set; }
    public required RuleTableJson DensityWeights { get; set; }
    public required float MinDensityThreshold { get; set; }
    public required float MaxDensityThreshold { get; set; }
}
