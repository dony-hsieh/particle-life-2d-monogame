namespace ParticleLife2D.Core.FileIO.FileModels;

public class SimulationSettingJson
{
    public bool WrappedBoundary { get; set; }
    public float TimeStepFactor { get; set; }
    public float RepulsionFactor { get; set; }
    public float VelocityDecayRatio { get; set; }
}
