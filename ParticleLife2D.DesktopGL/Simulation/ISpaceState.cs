using ParticleLife2D.DesktopGL.Simulation.Collections;
using ParticleLife2D.DesktopGL.Simulation.Command;
using ParticleLife2D.DesktopGL.Simulation.Types;
using System.Collections.Generic;

namespace ParticleLife2D.DesktopGL.Simulation;

public interface ISpaceState
{
    public int Width { get; }
    public int Height { get; }

    public bool SimulationPlaying { get; set; }
    public bool WrappedBoundary { get; set; }

    public float TimeStepFactor { get; set; }
    public float RepulsionFactor { get; set; }
    public float VelocityDecayRatio { get; set; }

    public IReadOnlyParticleTypeCollection ParticleTypes { get; }
    public IReadOnlyList<Particle> Particles { get; }

    public IReadOnlyRuleTableFloat MinInteractionRadii { get; }
    public IReadOnlyRuleTableFloat MaxInteractionRadii { get; }
    public IReadOnlyRuleTableFloat AttractionFactors { get; }
    public IReadOnlyRuleTableFloat DensityWeights { get; }

    public ICommandDispatcher CommandDispatcher { get; }
}
