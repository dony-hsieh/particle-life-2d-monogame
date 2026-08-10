namespace ParticleLife2D.DesktopGL.Simulation.Command;

public sealed record AddParticleTypeCommand : IDeferredCommand;
public sealed record RemoveParticleTypeCommand : IDeferredCommand;

public sealed record AddParticlesCommand(int Number) : IDeferredCommand;
public sealed record RemoveParticlesCommand(int Number) : IDeferredCommand;
