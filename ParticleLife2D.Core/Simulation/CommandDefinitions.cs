using Microsoft.Xna.Framework;
using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.Simulation.Collections;

namespace ParticleLife2D.Core.Simulation;

// Changes of simulation settings
public sealed record ChangeSimulationControlCommand(
    bool SimulationPlaying,
    bool WrappedBoundary,
    float TimeStepFactor) : ICommand;
public sealed record ChangePhysicsParameterCommand(
    float RepulsionFactor,
    float VelocityDecayRatio) : ICommand;
public sealed record ManualSimulationStepCommand(int Number) : ICommand;

// Changes of particle type
public sealed record AddParticleTypeCommand : ICommand;
public sealed record RemoveParticleTypeCommand : ICommand;
public sealed record ChangeParticleTypeColorCommand(int ParticleTypeId, Color Color) : ICommand;
public sealed record RandomizeParticleTypeColorsCommand : ICommand;

// Changes of the number of particles
public sealed record AddParticlesCommand(int Number) : ICommand;
public sealed record RemoveParticlesCommand(int Number) : ICommand;

// Randomize particle positions
public sealed record RandomizeParticlesCommand : ICommand;

// Changes of rule table
public sealed record ChangeRuleValueCommand(
    IReadOnlyRuleTableFloat RuleTable,
    int RowIndex,
    int ColIndex,
    float RuleValue) : ICommand;
public sealed record ChangeAllRuleValueCommand(
    IReadOnlyRuleTableFloat RuleTable,
    float RuleValue) : ICommand;
public sealed record ChangeRuleValueBoundsCommand(
    IReadOnlyRuleTableFloat RuleTable,
    float LowerBound,
    float UpperBound) : ICommand;
public sealed record RandomizeRuleTableCommand(IReadOnlyRuleTableFloat RuleTable) : ICommand;

// Density weight table
public sealed record ResetDensityWeightsCommand : ICommand;
public sealed record ChangeDensityThresholdsCommand(
    float MinDensityThreshold,
    float MaxDensityThreshold) : ICommand;

// Virtual operations with mouse tools
public sealed record ApplyParticleAttractorCommand(
    Vector2 Position,
    float EffectRadius,
    float AttractionFactor,
    int TargetParticleType) : ICommand;
public sealed record ApplyParticleTypeBrushCommand(
    Vector2 Position,
    float EffectRadius,
    bool UseFilter,
    int TargetParticleType,
    int FilterParticleType) : ICommand;
public sealed record ApplyParticleEraserCommand(
    Vector2 Position,
    float EffectRadius,
    int TargetParticleType) : ICommand;
public sealed record ApplyParticleBrushCommand(
    Vector2 Position,
    float EffectRadius,
    int ParticleNumber,
    int TargetParticleType) : ICommand;

// UniformGrid
public sealed record ChangeUGParallelBatchSize(int UGParallelBatchSize) : ICommand;
