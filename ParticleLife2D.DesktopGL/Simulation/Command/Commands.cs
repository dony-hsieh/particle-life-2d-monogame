using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Simulation.Collections;

namespace ParticleLife2D.DesktopGL.Simulation.Command;

// Changes of simulation settings
public sealed record ChangeSimulationControlCommand(
    bool SimulationPlaying,
    bool WrappedBoundary,
    float TimeStepFactor) : ICommand;
public sealed record ChangePhysicsParameterCommand(
    float RepulsionFactor,
    float VelocityDecayRatio) : ICommand;

// Changes of particle type
public sealed record AddParticleTypeCommand : ICommand;
public sealed record RemoveParticleTypeCommand : ICommand;
public sealed record ChangeParticleTypeColorCommand(int ParticleTypeId, Color Color) : ICommand;

// Changes of the number of particles
public sealed record AddParticlesCommand(int Number) : ICommand;
public sealed record RemoveParticlesCommand(int Number) : ICommand;

// Changes of rule table
public sealed record ChangeRuleValueCommand(
    IReadOnlyRuleTableFloat RuleTable,
    int RowIndex,
    int ColIndex,
    float RuleValue) : ICommand;
