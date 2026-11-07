namespace ParticleLife2D.Core.Simulation.Types;

public class SimulationSetting
{
    public bool WrappedBoundary { get; set; }
    public float TimeStepFactor { get; set; }
    public float RepulsionFactor { get; set; }
    public float VelocityDecayRatio { get; set; }
}
