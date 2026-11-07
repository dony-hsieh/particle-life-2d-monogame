using ParticleLife2D.Core.Simulation.Collections;

namespace ParticleLife2D.Core.Simulation.Types;

public class RuleParameter
{
    public required ParticleTypeCollection ParticleTypes { get; set; }
    public required RuleTableFloat AttractionFactors { get; set; }
    public required RuleTableFloat MinInteractionRadii { get; set; }
    public required RuleTableFloat MaxInteractionRadii { get; set; }
    public required RuleTableFloat DensityWeights { get; set; }
    public float MinDensityThreshold { get; set; }
    public float MaxDensityThreshold { get; set; }
}
