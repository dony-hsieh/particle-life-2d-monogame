using ParticleLife2D.DesktopGL.Simulation.Collections;
using ParticleLife2D.DesktopGL.Simulation.Types;
using System.Collections.Generic;

namespace ParticleLife2D.DesktopGL.Simulation;

public interface ISpaceState
{
    public int Width { get; }
    public int Height { get; }

    public bool SimulationPlaying { get; }
    public bool WrappedBoundary { get; }

    public float TimeStepFactor { get; }
    public float RepulsionFactor { get; }
    public float VelocityDecayRatio { get; }

    public float MinDensityThreshold { get; }
    public float MaxDensityThreshold { get; }

    public IReadOnlyParticleTypeCollection ParticleTypes { get; }
    public IReadOnlyList<Particle> Particles { get; }

    public IReadOnlyRuleTableFloat MinInteractionRadii { get; }
    public IReadOnlyRuleTableFloat MaxInteractionRadii { get; }
    public IReadOnlyRuleTableFloat AttractionFactors { get; }
    public IReadOnlyRuleTableFloat DensityWeights { get; }

    public IReadOnlyUniformGrid UniformGrid { get; }
}
